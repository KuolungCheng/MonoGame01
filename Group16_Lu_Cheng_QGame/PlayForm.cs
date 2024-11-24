using Group16_Lu_Cheng_QGame.Properties;

namespace Group16_Lu_Cheng_QGame
{
    public partial class PlayForm : Form
    {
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

        private GridType[,] gameGrid;

        // Prefix for naming the cell
        private const string CELL_PREFIX = "CELL";

        // Delimiter for separating the cell name parts
        private const string CELL_DELIMITER = "_";

        // Delimiter for separating the cell values
        private const string FILE_DELIMITER = ",";

        private const int INIT_TOP = 40;
        private const int INIT_LEFT = 40;
        private const int CELL_SIZE = 70;
        private const int CELL_GAP = 3;

        public PlayForm()
        {
            InitializeComponent();
        }

        private PictureBox currentSelectedBox = null;
        private PictureBox LastSelectedBox = null;

        private int boxNumber = 0;
        private int movesNumber = 0;

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ClearGameData();

                    LoadLevel(openFileDialog.FileName);
                }
            }
        }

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

                    CreateGrid(rows, columns);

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
                    txtBoxNumber.Text = boxNumber.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(
                    $"Failed to load level: {ex.Message}",
                    "Load Level");
            }
        }

        private void SetCellImage(PictureBox cell, GridType type)
        {
            switch (type)
            {
                case GridType.None:
                    cell.Image = Resources.square_white_1024;
                    break;
                case GridType.Wall:
                    cell.Image = Resources.wall_1024;
                    break;
                case GridType.RedDoor:
                    cell.Image = Resources.red_door_1024;
                    break;
                case GridType.GreenDoor:
                    cell.Image = Resources.green_door_1024;
                    break;
                case GridType.BlueDoor:
                    cell.Image = Resources.blue_door_1024;
                    break;
                case GridType.RedBox:
                    cell.Image = Resources.red_block_1024;
                    boxNumber++;
                    break;
                case GridType.GreenBox:
                    cell.Image = Resources.green_block_1024;
                    boxNumber++;
                    break;
                case GridType.BlueBox:
                    cell.Image = Resources.blue_block_1024;
                    boxNumber++;
                    break;
            }
        }

        private void SetDestinationCellImage(PictureBox cell, GridType type)
        {
            // update selected box object
            currentSelectedBox = cell;

            // update last selected box object
            LastSelectedBox = cell;

            switch (type)
            {
                case GridType.RedBox:
                    cell.Image = Resources.red_box_selected_1024;
                    break;
                case GridType.GreenBox:
                    cell.Image = Resources.green_box_selected_1024;
                    break;
                case GridType.BlueBox:
                    cell.Image = Resources.blue_box_selected_1024;
                    break;
            }
        }

        private void CreateGrid(int rows, int columns)
        {
            ClearGrid();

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
                        //BackColor = Color.FromArgb(100, 100, 100), // System Color: WindowsFrame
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

        private void Cell_Click(object sender, EventArgs e)
        {
            PictureBox cell = (PictureBox)sender;

            if (cell != null)
            {
                // Get the indices from the cell name
                string[] indices = cell.Name.Split(CELL_DELIMITER);
                int row = int.Parse(indices[1]);
                int column = int.Parse(indices[2]);

                GridType gridType = gameGrid[row, column];

                switch (gridType)
                {
                    case GridType.RedBox:
                        cell.Image = Resources.red_box_selected_1024;
                        currentSelectedBox = cell;

                        resetCellImage(cell);
                        LastSelectedBox = cell;
                        break;
                    case GridType.BlueBox:
                        cell.Image = Resources.blue_box_selected_1024;
                        currentSelectedBox = cell;

                        resetCellImage(cell);
                        LastSelectedBox = cell;

                        break;
                    case GridType.GreenBox:
                        cell.Image = Resources.green_box_selected_1024;
                        currentSelectedBox = cell;

                        resetCellImage(cell);
                        LastSelectedBox = cell;
                        break;
                    default:
                        break;
                }
            }
        }

        private void resetCellImage(PictureBox currentCell)
        {
            if (LastSelectedBox != null && LastSelectedBox.Name != currentCell.Name)
            {
                string[] indices = LastSelectedBox.Name.Split(CELL_DELIMITER);
                int row = int.Parse(indices[1]);
                int column = int.Parse(indices[2]);

                GridType gridType = gameGrid[row, column];

                switch (gridType)
                {
                    case GridType.RedBox:
                        LastSelectedBox.Image = Resources.red_block_1024;
                        break;
                    case GridType.BlueBox:
                        LastSelectedBox.Image = Resources.blue_block_1024;
                        break;
                    case GridType.GreenBox:
                        LastSelectedBox.Image = Resources.green_block_1024;
                        break;
                    default:
                        break;
                }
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

        private void ShowInformation(string text, string caption)
        {
            MessageBox.Show(
                text,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowError(string text, string caption)
        {
            MessageBox.Show(
                text,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void btnUpArrow_Click(object sender, EventArgs e)
        {
            if (currentSelectedBox == null)
            {
                ShowError("Please firstly load one gaming map and choose one box", "Playing Game");
                return;
            }

            DisplayMovesNumber();

            string[] indices = currentSelectedBox.Name.Split(CELL_DELIMITER);
            int row = int.Parse(indices[1]);
            int column = int.Parse(indices[2]);

            GridType selectBoxType = gameGrid[row, column];

            //clear original box
            gameGrid[row, column] = GridType.None;
            currentSelectedBox.Image = Resources.square_white_1024;

            for (int i = row - 1; i >= 0; i--)
            {
                if (!IsCellNone(i, column))
                {
                    //if the box meet the same color's door, make current selected box disappeared
                    if ((gameGrid[i, column] == GridType.RedDoor && selectBoxType == GridType.RedBox) ||
                        (gameGrid[i, column] == GridType.GreenDoor && selectBoxType == GridType.GreenBox) ||
                        (gameGrid[i, column] == GridType.BlueDoor && selectBoxType == GridType.BlueBox))
                    {
                        RemoveBox();
                    }
                    else
                    {
                        //move box to new cell
                        PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{i + 1}{CELL_DELIMITER}{column}", true)[0] as PictureBox;
                        gameGrid[i + 1, column] = selectBoxType;
                        SetDestinationCellImage(cell, selectBoxType);
                    }
                    break;
                }
                else if (i == 0)
                {
                    //move box to new cell
                    PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{i}{CELL_DELIMITER}{column}", true)[0] as PictureBox;
                    gameGrid[i, column] = selectBoxType;
                    SetDestinationCellImage(cell, selectBoxType);
                }
            }
        }

        private void btnDownArrow_Click(object sender, EventArgs e)
        {
            if (currentSelectedBox == null)
            {
                ShowError("Please firstly load one gaming map and choose one box", "Playing Game");
                return;
            }

            DisplayMovesNumber();

            string[] indices = currentSelectedBox.Name.Split(CELL_DELIMITER);
            int row = int.Parse(indices[1]);
            int column = int.Parse(indices[2]);

            GridType selectBoxType = gameGrid[row, column];

            //clear original box
            gameGrid[row, column] = GridType.None;
            currentSelectedBox.Image = Resources.square_white_1024;

            for (int i = row + 1; i < gameGrid.GetLength(0); i++)
            {
                if (!IsCellNone(i, column))
                {
                    //if the box meet the same color's door, make current selected box disappeared
                    if ((gameGrid[i, column] == GridType.RedDoor && selectBoxType == GridType.RedBox) ||
                        (gameGrid[i, column] == GridType.GreenDoor && selectBoxType == GridType.GreenBox) ||
                        (gameGrid[i, column] == GridType.BlueDoor && selectBoxType == GridType.BlueBox))
                    {
                        RemoveBox();
                    }
                    else
                    {
                        //move box to new cell
                        PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{i - 1}{CELL_DELIMITER}{column}", true)[0] as PictureBox;
                        gameGrid[i - 1, column] = selectBoxType;
                        SetDestinationCellImage(cell, selectBoxType);
                    }
                    break;
                }
                else if (i == gameGrid.GetLength(0) - 1)
                {
                    //move box to new cell
                    PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{i}{CELL_DELIMITER}{column}", true)[0] as PictureBox;
                    gameGrid[i, column] = selectBoxType;
                    SetDestinationCellImage(cell, selectBoxType);
                }
            }

        }

        private void btnLeftArrow_Click(object sender, EventArgs e)
        {
            if (currentSelectedBox == null)
            {
                ShowError("Please firstly load one gaming map and choose one box", "Playing Game");
                return;
            }

            DisplayMovesNumber();

            string[] indices = currentSelectedBox.Name.Split(CELL_DELIMITER);
            int row = int.Parse(indices[1]);
            int column = int.Parse(indices[2]);

            GridType selectBoxType = gameGrid[row, column];

            //clear original box
            gameGrid[row, column] = GridType.None;
            currentSelectedBox.Image = Resources.square_white_1024;

            for (int j = column - 1; j >= 0; j--)
            {
                if (!IsCellNone(row, j))
                {
                    if ((gameGrid[row, j] == GridType.RedDoor && selectBoxType == GridType.RedBox) ||
                        (gameGrid[row, j] == GridType.GreenDoor && selectBoxType == GridType.GreenBox) ||
                        (gameGrid[row, j] == GridType.BlueDoor && selectBoxType == GridType.BlueBox))
                    {
                        RemoveBox();
                    }
                    else
                    {
                        //move box to new cell
                        PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{row}{CELL_DELIMITER}{j + 1}", true)[0] as PictureBox;
                        gameGrid[row, j + 1] = selectBoxType;
                        SetDestinationCellImage(cell, selectBoxType);
                    }
                    break;
                }
                else if (j == 0)
                {
                    //move box to new cell
                    PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{row}{CELL_DELIMITER}{j}", true)[0] as PictureBox;
                    gameGrid[row, j] = selectBoxType;
                    SetDestinationCellImage(cell, selectBoxType);
                }
            }
        }

        private void btnRightArrow_Click(object sender, EventArgs e)
        {
            if (currentSelectedBox == null)
            {
                ShowError("Please firstly load one gaming map and choose one box", "Playing Game");
                return;
            }

            DisplayMovesNumber();

            string[] indices = currentSelectedBox.Name.Split(CELL_DELIMITER);
            int row = int.Parse(indices[1]);
            int column = int.Parse(indices[2]);

            GridType selectBoxType = gameGrid[row, column];

            //clear original box
            gameGrid[row, column] = GridType.None;
            currentSelectedBox.Image = Resources.square_white_1024;

            for (int j = column + 1; j < gameGrid.GetLength(1); j++)
            {
                if (!IsCellNone(row, j))
                {
                    if ((gameGrid[row, j] == GridType.RedDoor && selectBoxType == GridType.RedBox) ||
                        (gameGrid[row, j] == GridType.GreenDoor && selectBoxType == GridType.GreenBox) ||
                        (gameGrid[row, j] == GridType.BlueDoor && selectBoxType == GridType.BlueBox))
                    {
                        RemoveBox();
                    }
                    else
                    {
                        //move box to new cell
                        PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{row}{CELL_DELIMITER}{j - 1}", true)[0] as PictureBox;
                        gameGrid[row, j - 1] = selectBoxType;
                        SetDestinationCellImage(cell, selectBoxType);
                    }
                    break;
                }
                else if (j == gameGrid.GetLength(1) - 1)
                {
                    //move box to new cell
                    PictureBox cell = Controls.Find($"{CELL_PREFIX}{CELL_DELIMITER}{row}{CELL_DELIMITER}{j}", true)[0] as PictureBox;
                    gameGrid[row, j] = selectBoxType;
                    SetDestinationCellImage(cell, selectBoxType);
                }
            }
        }

        private void RemoveBox()
        {
            // update selected box object
            currentSelectedBox = null;

            // update last selected box object
            LastSelectedBox = null;

            boxNumber--;

            txtBoxNumber.Text = boxNumber.ToString();

            if (boxNumber == 0)
            {
                ShowInformation("This level has been end", "Game over");
                ClearGameData();
                ClearGrid();
            }
        }

        private void ClearGameData()
        {
            boxNumber = 0;
            movesNumber = 0;
            txtMoveNumber.Text = "0";
            txtBoxNumber.Text = "0";
            currentSelectedBox = null;
            LastSelectedBox = null;
        }

        private bool IsCellNone(int row, int column)
        {
            if (gameGrid[row, column] == GridType.None)
                return true;
            else
                return false;
        }

        private void DisplayMovesNumber()
        {
            movesNumber++;
            txtMoveNumber.Text = movesNumber.ToString();
        }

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
