
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using YMH219_FaceRecognition_New.Services;

namespace YMH219_FaceRecognition_New;

public partial class Form1 : Form
{
    private readonly FaceDetectionService detector = new();

    private PictureBox pictureBox = null!;
    private Label statusLabel = null!;
    private Label countLabel = null!;
    private Label fileLabel = null!;
    private string? selectedImage;

    private readonly Color background = Color.FromArgb(14, 19, 32);
    private readonly Color sidebarColor = Color.FromArgb(20, 27, 44);
    private readonly Color cardColor = Color.FromArgb(27, 36, 55);
    private readonly Color purple = Color.FromArgb(117, 104, 245);
    private readonly Color cyan = Color.FromArgb(39, 184, 209);
    private readonly Color white = Color.FromArgb(244, 245, 250);
    private readonly Color muted = Color.FromArgb(146, 157, 180);

    public Form1()
    {
        BuildInterface();
    }

    private void BuildInterface()
    {
        Text = "FACE AI - Face Detection System";
        Size = new Size(1200, 760);
        MinimumSize = new Size(950, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = background;
        Font = new Font("Segoe UI", 10);

        Panel sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = sidebarColor,
            Padding = new Padding(18)
        };
        Controls.Add(sidebar);

        Label logo = MakeLabel("◈  FACE AI", purple, 21, true);
        logo.Dock = DockStyle.Top;
        logo.Height = 75;
        sidebar.Controls.Add(logo);

        Label menuTitle = MakeLabel("MAIN MENU", muted, 9, true);
        menuTitle.Dock = DockStyle.Top;
        menuTitle.Height = 45;
        sidebar.Controls.Add(menuTitle);

        Label menuItem = MakeLabel("▣   Face Detection", white, 11, true);
        menuItem.Dock = DockStyle.Top;
        menuItem.Height = 48;
        sidebar.Controls.Add(menuItem);

        Label sideInfo = MakeLabel(
            "OpenCV Face Detection\n\nSelect an image and let the system detect faces automatically.",
            muted, 9);
        sideInfo.Dock = DockStyle.Bottom;
        sideInfo.Height = 130;
        sidebar.Controls.Add(sideInfo);

        Panel main = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(28),
            BackColor = background
        };
        Controls.Add(main);
        main.BringToFront();

        Label heading = MakeLabel(
            "Face Detection Dashboard", white, 23, true);
        heading.Dock = DockStyle.Top;
        heading.Height = 55;
        main.Controls.Add(heading);

        Label subtitle = MakeLabel(
            "Detect and count faces in your images using OpenCV.",
            muted, 10);
        subtitle.Dock = DockStyle.Top;
        subtitle.Height = 35;
        main.Controls.Add(subtitle);

        statusLabel = MakeLabel(
            "●  Ready - Select an image to begin", cyan, 10);
        statusLabel.Dock = DockStyle.Bottom;
        statusLabel.Height = 42;
        main.Controls.Add(statusLabel);

        TableLayoutPanel layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = background,
            Padding = new Padding(0, 12, 0, 12)
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 70));
        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 30));

        main.Controls.Add(layout);
        layout.BringToFront();

        Panel imageCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = cardColor,
            Padding = new Padding(15),
            Margin = new Padding(0, 0, 15, 0)
        };
        layout.Controls.Add(imageCard, 0, 0);

        Label previewTitle = MakeLabel(
            "IMAGE PREVIEW", white, 11, true);
        previewTitle.Dock = DockStyle.Top;
        previewTitle.Height = 40;
        imageCard.Controls.Add(previewTitle);

        pictureBox = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 24, 39),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle
        };
        imageCard.Controls.Add(pictureBox);
        pictureBox.BringToFront();

        Panel rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = background
        };
        layout.Controls.Add(rightPanel, 1, 0);

        Panel resultCard = new Panel
        {
            Dock = DockStyle.Top,
            Height = 155,
            BackColor = cardColor,
            Padding = new Padding(16)
        };
        rightPanel.Controls.Add(resultCard);

        Label resultTitle = MakeLabel(
            "DETECTION RESULT", muted, 9, true);
        resultTitle.Dock = DockStyle.Top;
        resultTitle.Height = 30;
        resultCard.Controls.Add(resultTitle);

        countLabel = MakeLabel("0", cyan, 38, true);
        countLabel.Dock = DockStyle.Top;
        countLabel.Height = 65;
        resultCard.Controls.Add(countLabel);

        Label detectedText = MakeLabel(
            "Faces detected", white, 10);
        detectedText.Dock = DockStyle.Top;
        detectedText.Height = 30;
        resultCard.Controls.Add(detectedText);

        Button selectButton = MakeButton(
            "＋  Select Image", purple);
        selectButton.Dock = DockStyle.Top;
        selectButton.Height = 48;
        selectButton.Margin = new Padding(0, 15, 0, 8);
        selectButton.Click += SelectImage;
        rightPanel.Controls.Add(selectButton);

        Button detectButton = MakeButton(
            "◉  Detect Faces", cyan);
        detectButton.Dock = DockStyle.Top;
        detectButton.Height = 48;
        detectButton.Click += DetectFaces;
        rightPanel.Controls.Add(detectButton);

        Button clearButton = MakeButton(
            "✕  Clear Image", Color.FromArgb(65, 75, 95));
        clearButton.Dock = DockStyle.Top;
        clearButton.Height = 45;
        clearButton.Click += ClearImage;
        rightPanel.Controls.Add(clearButton);

        fileLabel = MakeLabel("No image selected", muted, 9);
        fileLabel.Dock = DockStyle.Top;
        fileLabel.Height = 65;
        rightPanel.Controls.Add(fileLabel);
    }

    private Label MakeLabel(
        string text, Color color, float size, bool bold = false)
    {
        return new Label
        {
            Text = text,
            ForeColor = color,
            Font = new Font(
                "Segoe UI",
                size,
                bold ? FontStyle.Bold : FontStyle.Regular),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private Button MakeButton(string text, Color color)
    {
        return new Button
        {
            Text = text,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Height = 45,
            FlatAppearance = { BorderSize = 0 }
        };
    }

    private void SelectImage(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Select an image",
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        selectedImage = dialog.FileName;

        using var stream = new FileStream(
            selectedImage, FileMode.Open, FileAccess.Read);

        using var temporaryImage = Image.FromStream(stream);

        pictureBox.Image?.Dispose();
        pictureBox.Image = new Bitmap(temporaryImage);

        fileLabel.Text = Path.GetFileName(selectedImage);
        countLabel.Text = "0";
        statusLabel.Text = "●  Image loaded successfully";
        statusLabel.ForeColor = cyan;
    }

    private void DetectFaces(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(selectedImage))
        {
            MessageBox.Show(
                "Please select an image first.",
                "FACE AI",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        string? outputPath = null;

        try
        {
            string cascadePath = Path.Combine(
                AppContext.BaseDirectory,
                "Models",
                "haarcascade_frontalface_default.xml");

            if (!File.Exists(cascadePath))
                throw new FileNotFoundException(
                    "Face detection model not found.");

            outputPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid() + ".jpg");

            int faces = detector.DetectFaces(
                selectedImage,
                cascadePath,
                outputPath);

            using (var resultImage = Image.FromFile(outputPath))
            {
                pictureBox.Image?.Dispose();
                pictureBox.Image = new Bitmap(resultImage);
            }

            countLabel.Text = faces.ToString();
            statusLabel.Text =
                "●  Detection completed successfully";
            statusLabel.ForeColor =
                Color.FromArgb(63, 190, 139);
        }
        catch (Exception ex)
        {
            statusLabel.Text = "●  Detection failed";
            statusLabel.ForeColor =
                Color.FromArgb(220, 83, 105);

            MessageBox.Show(
                ex.Message,
                "Detection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (outputPath != null && File.Exists(outputPath))
            {
                try
                {
                    File.Delete(outputPath);
                }
                catch
                {
                    // Temporary file will be cleaned up later.
                }
            }
        }
    }

    private void ClearImage(object? sender, EventArgs e)
    {
        pictureBox.Image?.Dispose();
        pictureBox.Image = null;

        selectedImage = null;
        countLabel.Text = "0";
        fileLabel.Text = "No image selected";

        statusLabel.Text =
            "●  Ready - Select an image to begin";
        statusLabel.ForeColor = cyan;
    }
}
