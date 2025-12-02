using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RobotOM;

namespace Digital_Twin_of_UT_bridge
{
    public class Robot
    {
        public static RobotApplication Application { get; set; }

        public static RobotProject Project { get; set; }

        public static RobotSimpleCase LoadCase { get; set; }

        public static void OpenRobotApplication()
        {
            Application = new RobotApplication();
            Project = Application.Project;
            Project.Open(@"E:\Current Data\PhD Studies\SUT\Official Documents\Erasmus Mobility Grant\Summer school pourtgal 2024\HW Summer Course\SC_Project\Lisbona 2024_simple.rtd");

            var caseNumber = Project.Structure.Cases.FreeNumber;
            LoadCase = Project.Structure.Cases.CreateSimple(caseNumber, "Validation Case", IRobotCaseNature.I_CN_EXPLOATATION, IRobotCaseAnalizeType.I_CAT_STATIC_LINEAR);

        }

        public static void CloseRobotApplication()
        {
            Project.Close();
        }

        public static double[] Simulate(double x, double q, int[] nodes)
        {
            // Clear load case:
            if (LoadCase.Records.Count > 0)
            {
                for (int n = 1; n <= LoadCase.Records.Count; n++)
                {
                    LoadCase.Records.Delete(n);
                }
            }

            var load = (IRobotLoadRecordInContour)LoadCase.Records.Create(IRobotLoadRecordType.I_LRT_IN_CONTOUR);

            // Set values of the load (Q):
            load.SetValue((short)IRobotInContourRecordValues.I_ICRV_PZ1, -1000 * q);
            load.SetValue((short)IRobotInContourRecordValues.I_ICRV_PZ2, -1000 * q);
            load.SetValue((short)IRobotInContourRecordValues.I_ICRV_PZ3, -1000 * q);

            // Set placement of the load (X):
            load.SetValue((short)IRobotInContourRecordValues.I_ICRV_NPOINTS, 4);
            load.SetContourPoint(1, x - 0.5, 0.5, 0.0);
            load.SetContourPoint(2, x + 0.5, 0.5, 0.0);
            load.SetContourPoint(3, x + 0.5, -0.5, 0.0);
            load.SetContourPoint(4, x - 0.5, -0.5, 0.0);
            load.Objects.AddOne(10000);

            // Set direction of the load:
            load.SetVector(0, 0, -1);

            // Calculate the model:
            Project.CalcEngine.Calculate();

            double a = 15598.4426; // mm2
            double i = 920834571.7757; // mm4
            double z = 300.0; // mm
            double e = 210.0; // GPa

            double[] strains=new double[nodes.Length];
            for (int j = 0; j < nodes.Length; j++)
            {
                var fx = Project.Structure.Results.Bars.Forces.Value(nodes[j], LoadCase.Number, 0.999).FX; // N
                var my = Project.Structure.Results.Bars.Forces.Value(nodes[j], LoadCase.Number, 0.999).MY; // Nm
                var stress = fx / a + 1000.0 * my * z / i; // MPa
                var strain = 1000000.0 * stress / (1000 * e);
                strains[j] = strain;
            }
            return strains;
        }
    }
}