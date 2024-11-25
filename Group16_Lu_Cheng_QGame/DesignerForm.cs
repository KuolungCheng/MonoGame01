using Group16_Lu_Cheng_QGame.Properties;

namespace Group16_Lu_Cheng_QGame
{
    public partial class DesignerForm : Form
    {
        // Grid types
        public enum GridType
        {
            None,
            Wall,
            RedDoor,
            GreenDoor,
            BlueDoor,
            RedBox,
            GreenBox,
            BlueBox
        }

        // Grid array to store the game grid
        private GridType[,] gameGrid;

        // Current selected game tool from Toolbox
        private GridType gameTool;

        // Current selected game tool button
        private Button gameToolButton;

        // Prefix for naming the cell
        private const string CELL_PREFIX = "CELL";

        // Delimiter for separating the cell name parts
        private const string CELL_DELIMITER = "_";

        // Delimiter for separating the cell values
        private const string FILE_DELIMITER = ",";

        // Constants for generating the grid
        private const int MIN_GRID_SIZE = 5;
        private const int MAX_GRID_SIZE = 15;
        private const int INIT_TOP = 40;
        private const int INIT_LEFT = 40;
        private const int CELL_SIZE = 70;
        private const int CELL_GAP = 3;

        // Color settings for QGame
        private Color QGAME_YELLOW = Color.FromArgb(252, 182, 12);
        private Color QGAME_GREY = Color.FromArgb(100, 100, 100);

        /// <summary>
        /// Constructor
        /// </summary>
        public DesignerForm()
        {
            InitializeComponent();
            SetupComboBoxes();
            ResetToolbox();
        }

        /// <summary>
        /// Setup comboBoxRows and comboBoxColumns with values between MIN_GRID_SIZE and MAX_GRID_SIZE
        /// </summary>
        private void SetupComboBoxes()
        {
            for (int i = MIN_GRID_SIZE; i <= MAX_GRID_SIZE; i++)
            {
                comboBoxRows.Items.Add(i);
                comboBoxColumns.Items.Add(i);
            }
        }

        /// <summary>
        /// Reset the state of the Toolbox
        /// </summary>
        private void ResetToolbox()
        {
            string defaultToolButton = "btnNone";

            // Reset the the game tool
            gameTool = GridType.None;

            // Reset the foreground color of the previous game tool button
            if (gameToolButton != null)
            {
                gameToolButton.ForeColor = Color.White;
            }

            // Set the state of the current Toolbox
            gameToolButton = panelLeft.Controls.Find(defaultToolButton, true)[0] as Button;
            gameToolButton.ForeColor = QGAME_YELLOW;
        }

        /// <summary>
        /// Generate a grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Check if the user has selected both rows and columns before generating the grid
            if (comboBoxRows.SelectedItem == null || comboBoxColumns.SelectedItem == null)
            {
                ShowInformation(
                    "Please select rows and columns first.",
                    "Generate Grid");
                return;
            }

            // If in the middle of a level design process, ask the user for confirmation
            if (gameGrid != null)
            {
                if (MessageBox.Show(
                    "Are you sure you want to abandon the current level and start a new one?",
                    "Confirm Generate",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }

            ResetToolbox();
            CreateGrid();
        }

        /// <summary>
        /// Create a new grid based on the values of comboBoxRows and comboBoxColumns
        /// </summary>
        private void CreateGrid()
        {
            ClearGrid();

            // Get the number of rows and columns, and initialize the game grid
            int rows = (int)comboBoxRows.SelectedItem;
            int columns = (int)comboBoxColumns.SelectedItem;
            gameGrid = new GridType[rows, columns];

            // Set initial positions
            int x = INIT_LEFT;
            int y = INIT_TOP;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    // Create a new PictureBox for each cell
                    PictureBox pictureBox = new PictureBox
                    {
                        Name = $"{CELL_PREFIX}{CELL_DELIMITER}{i}{CELL_DELIMITER}{j}",
                        Location = new Point(x, y),
                        Size = new Size(CELL_SIZE, CELL_SIZE),
                        BackColor = QGAME_GREY, // System Color: WindowsFrame
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };

                    // Add the PictureBox to the panelMain
                    panelMain.Controls.Add(pictureBox);
                    pictureBox.Click += Cell_Click;
                    x += CELL_SIZE + CELL_GAP;
                }

                // Set new positions for the next row
                x = INIT_LEFT;
                y += CELL_SIZE + CELL_GAP;
            }
        }

        /// <summary>
        /// Clear existing grid
        /// </summary>
        private void ClearGrid()
        {
            // Iterate through all Controls on the panelMain
            for (int i = panelMain.Controls.Count - 1; i >= 0; i--)
            {
                var control = panelMain.Controls[i];

                // Check if the Control is a cell used to generate the grid
                if (control is PictureBox && control.Name.StartsWith(CELL_PREFIX))
                {
                    panelMain.Controls.RemoveAt(i);
                }
            }

            // Reset the grid array
            gameGrid = null;
        }

        /// <summary>
        /// Event handler for the grid cell click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cell_Click(object sender, EventArgs e)
        {
            PictureBox cell = (PictureBox)sender;

            if (cell != null)
            {
                // Get the indices from the cell name
                string[] indices = cell.Name.Split(CELL_DELIMITER);
                int row = int.Parse(indices[1]);
                int column = int.Parse(indices[2]);

                // Set the game tool and cell image
                gameGrid[row, column] = gameTool;
                SetCellImage(cell, gameTool);
            }
        }

        /// <summary>
        /// Set the image of a grid cell based on the grid type
        /// </summary>
        /// <param name="cell"></param>
        /// <param name="type"></param>
        private void SetCellImage(PictureBox cell, GridType type)
        {
            switch (type)
            {
                case GridType.None:
                    cell.Image = null;
                    break;
                case GridType.Wall:
                    cell.Image = Resources.Wall;
                    break;
                case GridType.RedDoor:
                    cell.Image = Resources.RedDoor;
                    break;
                case GridType.GreenDoor:
                    cell.Image = Resources.GreenDoor;
                    break;
                case GridType.BlueDoor:
                    cell.Image = Resources.BlueDoor;
                    break;
                case GridType.RedBox:
                    cell.Image = Resources.RedBox;
                    break;
                case GridType.GreenBox:
                    cell.Image = Resources.GreenBox;
                    break;
                case GridType.BlueBox:
                    cell.Image = Resources.BlueBox;
                    break;
            }
        }

        /// <summary>
        /// Event handler for the Toolbox button click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tool_Click(object sender, EventArgs e)
        {
            Button toolButton = (Button)sender;

            // Reset the foreground color of the previous game tool button
            if (gameToolButton != null)
            {
                gameToolButton.ForeColor = Color.White;
            }

            // Set the current game tool based on the clicked Toolbox button
            gameTool = (GridType)Enum.Parse(typeof(GridType), toolButton.Text.Replace(" ", ""));

            // Set the foreground color of the current game tool button
            toolButton.ForeColor = QGAME_YELLOW;
            gameToolButton = toolButton;
        }

        /// <summary>
        /// Event handler for the Load button click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadLevel(openFileDialog.FileName);
                }
            }
        }

        /// <summary>
        /// Load the level design from a file
        /// </summary>
        /// <param name="filename"></param>
        private void LoadLevel(string filename)
        {
            try
            {
                // Check if the file exists
                if (!File.Exists(filename))
                {
                    ShowError(
                        $"File not found.",
                        "Load Level");
                    return;
                }

                using (StreamReader reader = new StreamReader(filename))
                {
                    string firstLine = reader.ReadLine();

                    // Check if the first line of the file is null or empty
                    if (string.IsNullOrEmpty(firstLine))
                    {
                        ShowError(
                            $"Invalid file format: File is empty.",
                            "Load Level");
                        return;
                    }

                    // Read grid dimensions
                    string[] dimensions = firstLine.Split(FILE_DELIMITER);

                    // Check if the first line contains two values for rows and columns
                    if (dimensions.Length != 2)
                    {
                        ShowError(
                            $"Invalid file format: Invalid grid dimensions.",
                            "Load Level");
                        return;
                    }

                    int rows = int.Parse(dimensions[0]);
                    int columns = int.Parse(dimensions[1]);

                    // Set ComboBox's values and create a new grid
                    comboBoxRows.SelectedItem = rows;
                    comboBoxColumns.SelectedItem = columns;
                    CreateGrid();

                    for (int i = 0; i < rows; i++)
                    {
                        string line = reader.ReadLine();

                        // Check if the number of rows is correct
                        if (string.IsNullOrEmpty(line))
                        {
                            ShowError(
                                $"Invalid file format: Wrong number of rows.",
                                "Load Level");
                            return;
                        }

                        string[] cells = line.Split(FILE_DELIMITER);

                        // Check if the number of columns is correct
                        if (cells.Length != columns)
                        {
                            ShowError(
                                $"Invalid file format: Wrong number of columns.",
                                "Load Level");
                            return;
                        }

                        for (int j = 0; j < columns; j++)
                        {
                            // Parse the cell type from the file and update the game grid
                            GridType type = (GridType)Enum.Parse(typeof(GridType), cells[j]);
                            gameGrid[i, j] = type;

                            // Find the corresponding PictureBox and set its image
                            PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{i}{CELL_DELIMITER}{j}", true)[0] as PictureBox;
                            SetCellImage(cell, type);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(
                    $"Failed to load level: {ex.Message}",
                    "Load Level");
            }
        }

        /// <summary>
        /// Event handler for the Save button click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check if the game grid is generated before saving
            if (gameGrid == null)
            {
                ShowInformation(
                    "Please generate a grid first.",
                    "Save Level");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SaveLevel(saveFileDialog.FileName);
                }
            }
        }

        /// <summary>
        /// Save the current level design to a file
        /// </summary>
        /// <param name="filename"></param>
        private void SaveLevel(string filename)
        {
            try
            {
                // Count game tools
                int walls = 0;
                int doors = 0;
                int boxes = 0;

                foreach (GridType type in gameGrid)
                {
                    switch (type)
                    {
                        case GridType.Wall:
                            walls++;
                            break;
                        case GridType.RedDoor:
                        case GridType.GreenDoor:
                        case GridType.BlueDoor:
                            doors++;
                            break;
                        case GridType.RedBox:
                        case GridType.GreenBox:
                        case GridType.BlueBox:
                            boxes++;
                            break;
                    }
                }

                using (StreamWriter writer = new StreamWriter(filename))
                {
                    // Save grid dimensions
                    writer.WriteLine($"{gameGrid.GetLength(0)}{FILE_DELIMITER}{gameGrid.GetLength(1)}");

                    // Save grid cells
                    for (int i = 0; i < gameGrid.GetLength(0); i++)
                    {
                        for (int j = 0; j < gameGrid.GetLength(1); j++)
                        {
                            if (j < gameGrid.GetLength(1) - 1)
                            {
                                writer.Write($"{gameGrid[i, j]}{FILE_DELIMITER}");
                            }
                            else
                            {
                                writer.Write($"{gameGrid[i, j]}");
                            }
                        }

                        writer.WriteLine();
                    }
                }

                ShowInformation(
                    $"Level saved successfully.\nWalls: {walls}\nDoors: {doors}\nBoxes: {boxes}",
                    "Save Level");
            }
            catch (Exception ex)
            {
                ShowError(
                    $"Failed to save level: {ex.Message}",
                    "Save Level");
            }
        }

        /// <summary>
        /// Exit the Designer Panel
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

        /// <summary>
        /// Display an information MessageBox
        /// </summary>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        private void ShowInformation(string text, string caption)
        {
            MessageBox.Show(
                text,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Display an error MessageBox
        /// </summary>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        private void ShowError(string text, string caption)
        {
            MessageBox.Show(
                text,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
