using System;
using System.Linq;
using System.Windows.Forms;
using SortingLogic.Library.Algorithms;
using SortingLogic.Library.Enums;
using SortingLogic.Library.Interfaces;
using SortingLogic.Library.Models;
using SortingLogic.Library.Services;
using SortingApp.UI.IO;
using SortingApp.UI.Visualization;

namespace SortingApp.UI
{
    public partial class MainForm : Form
    {
        private int[] _currentArray;

        public MainForm()
        {
            InitializeComponent();
            SetupDefaultUI();
        }

        private void SetupDefaultUI()
        {
            cmbGenMode.DataSource = Enum.GetValues(typeof(GenerationMode));
            cmbSortOrder.DataSource = Enum.GetValues(typeof(SortingLogic.Library.Enums.SortOrder));

            cmbAlgorithm.Items.AddRange(new string[] { "QuickSort", "HeapSort", "SmoothSort", "IntroSort" });
            cmbAlgorithm.SelectedIndex = 0;

            numSize.Minimum = 100;
            numSize.Maximum = 50000;

            var sizeInputBox = numSize.Controls.OfType<TextBox>().FirstOrDefault();
            if (sizeInputBox != null)
            {
                sizeInputBox.MaxLength = 5;
            }

            picVisualizer.Resize += (s, e) => UpdateVisuals();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int size = (int)numSize.Value;
                int min = (int)numMinVal.Value;
                int max = (int)numMaxVal.Value;
                GenerationMode mode = (GenerationMode)cmbGenMode.SelectedItem;

                _currentArray = ArrayGenerator.Generate(size, mode, min, max);

                ResetMetrics();
                UpdateVisuals();
            }
            catch (OutOfMemoryException)
            {
                MessageBox.Show("Memory allocation failed. Try a smaller array size.", "Memory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Generation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            if (_currentArray == null || _currentArray.Length == 0)
            {
                MessageBox.Show("Please generate or load an array first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ISorter sorter = GetSelectedSorter();
                SortingLogic.Library.Enums.SortOrder order = (SortingLogic.Library.Enums.SortOrder)cmbSortOrder.SelectedItem;

                SortMetrics metrics = sorter.Sort(_currentArray, order);

                UpdateMetricsDisplay(metrics);
                UpdateVisuals();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during sorting: {ex.Message}", "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ISorter GetSelectedSorter()
        {
            string selectedAlgorithm = cmbAlgorithm.SelectedItem.ToString();

            return selectedAlgorithm switch
            {
                "QuickSort" => new QuickSorter(),
                "HeapSort" => new HeapSorter(),
                "SmoothSort" => new SmoothSorter(),
                "IntroSort" => new IntroSorter(),
                _ => throw new InvalidOperationException("Unknown sorting algorithm selected.")
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentArray == null || _currentArray.Length == 0)
            {
                MessageBox.Show("Nothing to save. Generate an array first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Text Files|*.txt", Title = "Save Array" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FileManager.SaveArrayToFile(sfd.FileName, _currentArray);
                        MessageBox.Show("File saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not save file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Text Files|*.txt", Title = "Load Array" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int[] loadedArray = FileManager.LoadArrayFromFile(ofd.FileName);

                        if (loadedArray.Length < 100 || loadedArray.Length > 50000)
                        {
                            throw new InvalidOperationException($"File contains {loadedArray.Length} elements. Array size must be strictly between 100 and 50000.");
                        }

                        _currentArray = loadedArray;
                        ResetMetrics();
                        UpdateVisuals();
                        MessageBox.Show($"Loaded array of size {_currentArray.Length}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not load file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateVisuals()
        {
            if (_currentArray == null) return;

            if (_currentArray.Length <= 100)
            {
                txtArrayOutput.Text = string.Join("  ", _currentArray);
            }
            else
            {
                var first50 = string.Join("  ", _currentArray.Take(50));
                var last50 = string.Join("  ", _currentArray.Skip(_currentArray.Length - 50));

                txtArrayOutput.Text = $"{first50}\r\n\r\n  ... [ {_currentArray.Length - 100} elements hidden ] ...  \r\n\r\n{last50}";
            }

            using (var g = picVisualizer.CreateGraphics())
            {
                if (_currentArray.Length <= 300)
                {
                    SortingVisualizer.DrawArray(g, picVisualizer.Width, picVisualizer.Height, _currentArray);
                }
                else
                {
                    int[] truncatedArray = new int[100];
                    Array.Copy(_currentArray, 0, truncatedArray, 0, 50);
                    Array.Copy(_currentArray, _currentArray.Length - 50, truncatedArray, 50, 50);

                    SortingVisualizer.DrawArray(g, picVisualizer.Width, picVisualizer.Height, truncatedArray, isTruncated: true);
                }
            }
        }

        private void UpdateMetricsDisplay(SortMetrics metrics)
        {
            lblTime.Text = $"Execution Time: {metrics.ExecutionTime.TotalMilliseconds} ms";
            lblComparisons.Text = $"Comparisons: {metrics.Comparisons}";
            lblSwaps.Text = $"Swaps: {metrics.Swaps}";
        }

        private void ResetMetrics()
        {
            lblTime.Text = "Execution Time: 0 ms";
            lblComparisons.Text = "Comparisons: 0";
            lblSwaps.Text = "Swaps: 0";
        }
    }
}