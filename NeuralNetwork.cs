using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Digital_Twin_of_UT_bridge
{
    public static class NeuralNetwork
    {
        public static string PythonExe = @"C:\Users\Fawad\anaconda3\pkgs\python-3.8.19-h1aa4202_0\python.exe";

        public static double[] RunPythonModel(double[] inputData, bool printErrors = false)
        {
            string pythonScript = @"E:\Current Data\PhD Studies\SUT\Official Documents\Erasmus Mobility Grant\Summer school pourtgal 2024\HW Summer Course\SC_Project\Neural Network\NeuralNetwork.py";
            string input = string.Empty;
            for (int i = 0; i < inputData.Length; i++)
            {
                if (i == 0)
                {
                    input += inputData[i].ToString();
                }
                else
                {
                    input += "," + inputData[i].ToString();
                }
            }

            input = $"\"{pythonScript}\" -input {input}";

            string output = string.Empty;
            try
            {
                using (Process process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo(PythonExe)
                    {
                        Arguments = input,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    process.Start();
                    if (printErrors)
                    {
                        output = process.StandardError.ReadToEnd();
                        MessageBox.Show(output);

                        return new double[] { 0, 0 };
                    }
                    else
                    {
                        output = process.StandardOutput.ReadToEnd();
                        output = output.Replace(Environment.NewLine, string.Empty);
                    }

                    process.WaitForExit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new double[] { 0, 0 };
            }

            var values = output.Split(' ');
            var outputValues = new double[2];

            var index = 0;
            foreach (var value in values)
            {
                if (value.Length > 1)
                {
                    outputValues[index] = double.Parse(value);
                    index++;
                }
            }

            return outputValues;
        }
    }
}