/*
 * Project Name: QGame
 * Purpose: Create a puzzle game
 * Students: Shouhua Lu, Kuolung Cheng
 * Revision History:
 *   v1.0.0, 2024-10-20: Design the control panel
 *      - Icons: https://fonts.google.com/icons
 *      - Colors: Red: #E74C3C, Blue: #3498DB, Green: #2ECC71
 *   v1.1.0, 2024-10-24: Design the designer panel
 *   v1.2.0, 2024-10-26: Implement the QGame logic
 *   v2.0.0, 2024-11-22: Implement the game play logic
 *   v2.1.0, 2024-11-24: Design the play panel
 */
namespace Group16_Lu_Cheng_QGame
{
    public partial class ControlPanelForm : Form
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public ControlPanelForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Design QGame
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDesign_Click(object sender, EventArgs e)
        {
            DesignerForm designerForm = new DesignerForm();
            designerForm.ShowDialog();
        }

        /// <summary>
        /// Play QGame
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPlay_Click(object sender, EventArgs e)
        {
            // TODO Assignment 3
            PlayForm playForm = new PlayForm();
            playForm.ShowDialog();
        }

        /// <summary>
        /// Exit QGame
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
