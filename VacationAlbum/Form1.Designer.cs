namespace VacationAlbum
{
    partial class MainWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            this.ImageResizeContainer = new System.Windows.Forms.SplitContainer();
            this.DetailsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.PlaceNameEdit = new System.Windows.Forms.Button();
            this.TimeOfYearLabel = new System.Windows.Forms.Label();
            this.TimeOfYearText = new System.Windows.Forms.Label();
            this.TimeOfYearEdit = new System.Windows.Forms.Button();
            this.MustSeeLabel = new System.Windows.Forms.Label();
            this.MustSeeText = new System.Windows.Forms.Label();
            this.NotesLabel = new System.Windows.Forms.Label();
            this.NotesText = new System.Windows.Forms.Label();
            this.PlaceNameLabel = new System.Windows.Forms.Label();
            this.MustSeeEdit = new System.Windows.Forms.Button();
            this.NotesEdit = new System.Windows.Forms.Button();
            this.MainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.openImageDialog = new System.Windows.Forms.OpenFileDialog();
            this.TravelImage = new System.Windows.Forms.PictureBox();
            this.PlaceNameDivider = new System.Windows.Forms.PictureBox();
            this.TimeOfYearDivider = new System.Windows.Forms.PictureBox();
            this.BestTimeOfYearEndDivider = new System.Windows.Forms.PictureBox();
            this.MustSeeDivider = new System.Windows.Forms.PictureBox();
            this.MustSeeEndDivider = new System.Windows.Forms.PictureBox();
            this.NotesDivider = new System.Windows.Forms.PictureBox();
            this.ControlsDivider = new System.Windows.Forms.PictureBox();
            this.PictureBack = new System.Windows.Forms.PictureBox();
            this.PictureNext = new System.Windows.Forms.PictureBox();
            this.EditAll = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ImageResizeContainer)).BeginInit();
            this.ImageResizeContainer.Panel1.SuspendLayout();
            this.ImageResizeContainer.Panel2.SuspendLayout();
            this.ImageResizeContainer.SuspendLayout();
            this.DetailsLayout.SuspendLayout();
            this.MainLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TravelImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlaceNameDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeOfYearDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BestTimeOfYearEndDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MustSeeDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MustSeeEndDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotesDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ControlsDivider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EditAll)).BeginInit();
            this.SuspendLayout();
            // 
            // ImageResizeContainer
            // 
            this.MainLayout.SetColumnSpan(this.ImageResizeContainer, 5);
            this.ImageResizeContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ImageResizeContainer.Location = new System.Drawing.Point(0, 0);
            this.ImageResizeContainer.Margin = new System.Windows.Forms.Padding(0);
            this.ImageResizeContainer.Name = "ImageResizeContainer";
            // 
            // ImageResizeContainer.Panel1
            // 
            this.ImageResizeContainer.Panel1.Controls.Add(this.TravelImage);
            this.ImageResizeContainer.Panel1MinSize = 200;
            // 
            // ImageResizeContainer.Panel2
            // 
            this.ImageResizeContainer.Panel2.Controls.Add(this.DetailsLayout);
            this.ImageResizeContainer.Panel2MinSize = 200;
            this.ImageResizeContainer.Size = new System.Drawing.Size(818, 371);
            this.ImageResizeContainer.SplitterDistance = 476;
            this.ImageResizeContainer.SplitterWidth = 6;
            this.ImageResizeContainer.TabIndex = 1;
            // 
            // DetailsLayout
            // 
            this.DetailsLayout.BackColor = System.Drawing.Color.Transparent;
            this.DetailsLayout.ColumnCount = 2;
            this.DetailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.DetailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.DetailsLayout.Controls.Add(this.PlaceNameEdit, 1, 0);
            this.DetailsLayout.Controls.Add(this.TimeOfYearLabel, 0, 2);
            this.DetailsLayout.Controls.Add(this.TimeOfYearText, 0, 4);
            this.DetailsLayout.Controls.Add(this.TimeOfYearEdit, 1, 4);
            this.DetailsLayout.Controls.Add(this.MustSeeLabel, 0, 6);
            this.DetailsLayout.Controls.Add(this.MustSeeText, 0, 8);
            this.DetailsLayout.Controls.Add(this.NotesLabel, 0, 10);
            this.DetailsLayout.Controls.Add(this.NotesText, 0, 12);
            this.DetailsLayout.Controls.Add(this.PlaceNameLabel, 0, 0);
            this.DetailsLayout.Controls.Add(this.PlaceNameDivider, 0, 1);
            this.DetailsLayout.Controls.Add(this.TimeOfYearDivider, 0, 3);
            this.DetailsLayout.Controls.Add(this.BestTimeOfYearEndDivider, 0, 5);
            this.DetailsLayout.Controls.Add(this.MustSeeDivider, 0, 7);
            this.DetailsLayout.Controls.Add(this.MustSeeEndDivider, 0, 9);
            this.DetailsLayout.Controls.Add(this.NotesDivider, 0, 11);
            this.DetailsLayout.Controls.Add(this.MustSeeEdit, 1, 8);
            this.DetailsLayout.Controls.Add(this.NotesEdit, 1, 12);
            this.DetailsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DetailsLayout.Location = new System.Drawing.Point(0, 0);
            this.DetailsLayout.Name = "DetailsLayout";
            this.DetailsLayout.RowCount = 13;
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.41812F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.10802F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.41811F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.10802F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.41811F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.10802F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.DetailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.42159F));
            this.DetailsLayout.Size = new System.Drawing.Size(336, 371);
            this.DetailsLayout.TabIndex = 0;
            // 
            // PlaceNameEdit
            // 
            this.PlaceNameEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PlaceNameEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.PlaceNameEdit.Location = new System.Drawing.Point(258, 10);
            this.PlaceNameEdit.Name = "PlaceNameEdit";
            this.PlaceNameEdit.Size = new System.Drawing.Size(75, 34);
            this.PlaceNameEdit.TabIndex = 16;
            this.PlaceNameEdit.Text = "Edit";
            this.PlaceNameEdit.UseVisualStyleBackColor = false;
            this.PlaceNameEdit.Click += new System.EventHandler(this.PlaceNameEdit_Click);
            // 
            // TimeOfYearLabel
            // 
            this.TimeOfYearLabel.AutoSize = true;
            this.TimeOfYearLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeOfYearLabel.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeOfYearLabel.Location = new System.Drawing.Point(3, 64);
            this.TimeOfYearLabel.Name = "TimeOfYearLabel";
            this.TimeOfYearLabel.Size = new System.Drawing.Size(249, 31);
            this.TimeOfYearLabel.TabIndex = 0;
            this.TimeOfYearLabel.Text = "Best Time to Go";
            this.TimeOfYearLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // TimeOfYearText
            // 
            this.TimeOfYearText.AutoSize = true;
            this.TimeOfYearText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeOfYearText.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.TimeOfYearText.Location = new System.Drawing.Point(3, 105);
            this.TimeOfYearText.Name = "TimeOfYearText";
            this.TimeOfYearText.Size = new System.Drawing.Size(249, 54);
            this.TimeOfYearText.TabIndex = 1;
            this.TimeOfYearText.Text = "Time of Year";
            // 
            // TimeOfYearEdit
            // 
            this.TimeOfYearEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TimeOfYearEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.TimeOfYearEdit.Location = new System.Drawing.Point(258, 115);
            this.TimeOfYearEdit.Name = "TimeOfYearEdit";
            this.TimeOfYearEdit.Size = new System.Drawing.Size(75, 34);
            this.TimeOfYearEdit.TabIndex = 2;
            this.TimeOfYearEdit.Text = "Edit";
            this.TimeOfYearEdit.UseVisualStyleBackColor = false;
            this.TimeOfYearEdit.Click += new System.EventHandler(this.TimeOfYearEdit_Click);
            // 
            // MustSeeLabel
            // 
            this.MustSeeLabel.AutoSize = true;
            this.MustSeeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MustSeeLabel.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MustSeeLabel.Location = new System.Drawing.Point(3, 169);
            this.MustSeeLabel.Name = "MustSeeLabel";
            this.MustSeeLabel.Size = new System.Drawing.Size(249, 31);
            this.MustSeeLabel.TabIndex = 3;
            this.MustSeeLabel.Text = "Must See Attractions";
            this.MustSeeLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // MustSeeText
            // 
            this.MustSeeText.AutoSize = true;
            this.MustSeeText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MustSeeText.Location = new System.Drawing.Point(3, 210);
            this.MustSeeText.Name = "MustSeeText";
            this.MustSeeText.Size = new System.Drawing.Size(249, 54);
            this.MustSeeText.TabIndex = 4;
            this.MustSeeText.Text = "Must See";
            // 
            // NotesLabel
            // 
            this.NotesLabel.AutoSize = true;
            this.NotesLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NotesLabel.Location = new System.Drawing.Point(3, 274);
            this.NotesLabel.Name = "NotesLabel";
            this.NotesLabel.Size = new System.Drawing.Size(249, 31);
            this.NotesLabel.TabIndex = 5;
            this.NotesLabel.Text = "Other Notes";
            this.NotesLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // NotesText
            // 
            this.NotesText.AutoSize = true;
            this.NotesText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NotesText.Location = new System.Drawing.Point(3, 315);
            this.NotesText.Name = "NotesText";
            this.NotesText.Size = new System.Drawing.Size(249, 56);
            this.NotesText.TabIndex = 6;
            this.NotesText.Text = "Notes";
            // 
            // PlaceNameLabel
            // 
            this.PlaceNameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PlaceNameLabel.AutoSize = true;
            this.PlaceNameLabel.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlaceNameLabel.Location = new System.Drawing.Point(3, 0);
            this.PlaceNameLabel.Name = "PlaceNameLabel";
            this.PlaceNameLabel.Size = new System.Drawing.Size(249, 54);
            this.PlaceNameLabel.TabIndex = 7;
            this.PlaceNameLabel.Text = "Place Name";
            this.PlaceNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MustSeeEdit
            // 
            this.MustSeeEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.MustSeeEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.MustSeeEdit.Location = new System.Drawing.Point(258, 220);
            this.MustSeeEdit.Name = "MustSeeEdit";
            this.MustSeeEdit.Size = new System.Drawing.Size(75, 34);
            this.MustSeeEdit.TabIndex = 11;
            this.MustSeeEdit.Text = "Edit";
            this.MustSeeEdit.UseVisualStyleBackColor = false;
            this.MustSeeEdit.Click += new System.EventHandler(this.MustSeeEdit_Click);
            // 
            // NotesEdit
            // 
            this.NotesEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.NotesEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.NotesEdit.Location = new System.Drawing.Point(258, 326);
            this.NotesEdit.Name = "NotesEdit";
            this.NotesEdit.Size = new System.Drawing.Size(75, 34);
            this.NotesEdit.TabIndex = 12;
            this.NotesEdit.Text = "Edit";
            this.NotesEdit.UseVisualStyleBackColor = false;
            this.NotesEdit.Click += new System.EventHandler(this.NotesEdit_Click);
            // 
            // MainLayout
            // 
            this.MainLayout.ColumnCount = 5;
            this.MainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.MainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.MainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.MainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.MainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.MainLayout.Controls.Add(this.ImageResizeContainer, 0, 0);
            this.MainLayout.Controls.Add(this.ControlsDivider, 0, 1);
            this.MainLayout.Controls.Add(this.PictureBack, 0, 2);
            this.MainLayout.Controls.Add(this.PictureNext, 4, 2);
            this.MainLayout.Controls.Add(this.EditAll, 2, 2);
            this.MainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainLayout.Location = new System.Drawing.Point(0, 0);
            this.MainLayout.Margin = new System.Windows.Forms.Padding(4);
            this.MainLayout.Name = "MainLayout";
            this.MainLayout.RowCount = 3;
            this.MainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.MainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.MainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.MainLayout.Size = new System.Drawing.Size(818, 463);
            this.MainLayout.TabIndex = 0;
            // 
            // openImageDialog
            // 
            this.openImageDialog.DefaultExt = "png";
            this.openImageDialog.Filter = "Image|*.png;*.jpg|All Files (Careful!)|*.*";
            // 
            // TravelImage
            // 
            this.TravelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TravelImage.Image = global::VacationAlbum.Properties.Resources.munich;
            this.TravelImage.ImageLocation = "";
            this.TravelImage.Location = new System.Drawing.Point(0, 0);
            this.TravelImage.Margin = new System.Windows.Forms.Padding(0, 4, 4, 4);
            this.TravelImage.Name = "TravelImage";
            this.TravelImage.Size = new System.Drawing.Size(476, 371);
            this.TravelImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.TravelImage.TabIndex = 0;
            this.TravelImage.TabStop = false;
            this.TravelImage.Click += new System.EventHandler(this.TravelImage_Click);
            // 
            // PlaceNameDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.PlaceNameDivider, 2);
            this.PlaceNameDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PlaceNameDivider.Image = global::VacationAlbum.Properties.Resources.dark_background_pixel;
            this.PlaceNameDivider.Location = new System.Drawing.Point(3, 57);
            this.PlaceNameDivider.Name = "PlaceNameDivider";
            this.PlaceNameDivider.Size = new System.Drawing.Size(330, 4);
            this.PlaceNameDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PlaceNameDivider.TabIndex = 13;
            this.PlaceNameDivider.TabStop = false;
            // 
            // TimeOfYearDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.TimeOfYearDivider, 2);
            this.TimeOfYearDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeOfYearDivider.Image = global::VacationAlbum.Properties.Resources.medium_background_pixel;
            this.TimeOfYearDivider.Location = new System.Drawing.Point(3, 98);
            this.TimeOfYearDivider.Name = "TimeOfYearDivider";
            this.TimeOfYearDivider.Size = new System.Drawing.Size(330, 4);
            this.TimeOfYearDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TimeOfYearDivider.TabIndex = 10;
            this.TimeOfYearDivider.TabStop = false;
            // 
            // BestTimeOfYearEndDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.BestTimeOfYearEndDivider, 2);
            this.BestTimeOfYearEndDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BestTimeOfYearEndDivider.Image = global::VacationAlbum.Properties.Resources.dark_background_pixel;
            this.BestTimeOfYearEndDivider.Location = new System.Drawing.Point(3, 162);
            this.BestTimeOfYearEndDivider.Name = "BestTimeOfYearEndDivider";
            this.BestTimeOfYearEndDivider.Size = new System.Drawing.Size(330, 4);
            this.BestTimeOfYearEndDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BestTimeOfYearEndDivider.TabIndex = 14;
            this.BestTimeOfYearEndDivider.TabStop = false;
            // 
            // MustSeeDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.MustSeeDivider, 2);
            this.MustSeeDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MustSeeDivider.Image = global::VacationAlbum.Properties.Resources.medium_background_pixel;
            this.MustSeeDivider.Location = new System.Drawing.Point(3, 203);
            this.MustSeeDivider.Name = "MustSeeDivider";
            this.MustSeeDivider.Size = new System.Drawing.Size(330, 4);
            this.MustSeeDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.MustSeeDivider.TabIndex = 9;
            this.MustSeeDivider.TabStop = false;
            // 
            // MustSeeEndDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.MustSeeEndDivider, 2);
            this.MustSeeEndDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MustSeeEndDivider.Image = global::VacationAlbum.Properties.Resources.dark_background_pixel;
            this.MustSeeEndDivider.Location = new System.Drawing.Point(3, 267);
            this.MustSeeEndDivider.Name = "MustSeeEndDivider";
            this.MustSeeEndDivider.Size = new System.Drawing.Size(330, 4);
            this.MustSeeEndDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.MustSeeEndDivider.TabIndex = 15;
            this.MustSeeEndDivider.TabStop = false;
            // 
            // NotesDivider
            // 
            this.DetailsLayout.SetColumnSpan(this.NotesDivider, 2);
            this.NotesDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NotesDivider.Image = global::VacationAlbum.Properties.Resources.medium_background_pixel;
            this.NotesDivider.Location = new System.Drawing.Point(3, 308);
            this.NotesDivider.Name = "NotesDivider";
            this.NotesDivider.Size = new System.Drawing.Size(330, 4);
            this.NotesDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.NotesDivider.TabIndex = 8;
            this.NotesDivider.TabStop = false;
            // 
            // ControlsDivider
            // 
            this.MainLayout.SetColumnSpan(this.ControlsDivider, 5);
            this.ControlsDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ControlsDivider.Image = global::VacationAlbum.Properties.Resources.dark_background_pixel;
            this.ControlsDivider.Location = new System.Drawing.Point(0, 371);
            this.ControlsDivider.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.ControlsDivider.Name = "ControlsDivider";
            this.ControlsDivider.Size = new System.Drawing.Size(818, 4);
            this.ControlsDivider.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ControlsDivider.TabIndex = 4;
            this.ControlsDivider.TabStop = false;
            // 
            // PictureBack
            // 
            this.PictureBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PictureBack.Dock = System.Windows.Forms.DockStyle.Left;
            this.PictureBack.Image = global::VacationAlbum.Properties.Resources.page_left;
            this.PictureBack.Location = new System.Drawing.Point(0, 381);
            this.PictureBack.Margin = new System.Windows.Forms.Padding(0);
            this.PictureBack.Name = "PictureBack";
            this.PictureBack.Size = new System.Drawing.Size(82, 82);
            this.PictureBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBack.TabIndex = 2;
            this.PictureBack.TabStop = false;
            this.PictureBack.Click += new System.EventHandler(this.PictureBack_Click);
            // 
            // PictureNext
            // 
            this.PictureNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PictureNext.Dock = System.Windows.Forms.DockStyle.Right;
            this.PictureNext.Image = global::VacationAlbum.Properties.Resources.page_right;
            this.PictureNext.Location = new System.Drawing.Point(736, 381);
            this.PictureNext.Margin = new System.Windows.Forms.Padding(0);
            this.PictureNext.Name = "PictureNext";
            this.PictureNext.Size = new System.Drawing.Size(82, 82);
            this.PictureNext.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureNext.TabIndex = 1;
            this.PictureNext.TabStop = false;
            this.PictureNext.Click += new System.EventHandler(this.PictureNext_Click);
            // 
            // EditAll
            // 
            this.EditAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EditAll.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.EditAll.Image = global::VacationAlbum.Properties.Resources.edit;
            this.EditAll.Location = new System.Drawing.Point(281, 381);
            this.EditAll.Margin = new System.Windows.Forms.Padding(0);
            this.EditAll.Name = "EditAll";
            this.EditAll.Size = new System.Drawing.Size(256, 82);
            this.EditAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EditAll.TabIndex = 3;
            this.EditAll.TabStop = false;
            this.EditAll.Click += new System.EventHandler(this.EditAll_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(217)))), ((int)(((byte)(158)))));
            this.ClientSize = new System.Drawing.Size(818, 463);
            this.Controls.Add(this.MainLayout);
            this.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(500, 400);
            this.Name = "MainWindow";
            this.Text = "Vacation Album";
            this.ImageResizeContainer.Panel1.ResumeLayout(false);
            this.ImageResizeContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImageResizeContainer)).EndInit();
            this.ImageResizeContainer.ResumeLayout(false);
            this.DetailsLayout.ResumeLayout(false);
            this.DetailsLayout.PerformLayout();
            this.MainLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TravelImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlaceNameDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeOfYearDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BestTimeOfYearEndDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MustSeeDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MustSeeEndDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NotesDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ControlsDivider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EditAll)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PictureNext;
        private System.Windows.Forms.PictureBox PictureBack;
        private System.Windows.Forms.SplitContainer ImageResizeContainer;
        private System.Windows.Forms.TableLayoutPanel MainLayout;
        private System.Windows.Forms.PictureBox TravelImage;
        private System.Windows.Forms.TableLayoutPanel DetailsLayout;
        private System.Windows.Forms.Label TimeOfYearLabel;
        private System.Windows.Forms.Label TimeOfYearText;
        private System.Windows.Forms.Button TimeOfYearEdit;
        private System.Windows.Forms.Label MustSeeLabel;
        private System.Windows.Forms.Label MustSeeText;
        private System.Windows.Forms.Label NotesLabel;
        private System.Windows.Forms.Label NotesText;
        private System.Windows.Forms.Label PlaceNameLabel;
        private System.Windows.Forms.PictureBox NotesDivider;
        private System.Windows.Forms.PictureBox MustSeeDivider;
        private System.Windows.Forms.PictureBox TimeOfYearDivider;
        private System.Windows.Forms.Button MustSeeEdit;
        private System.Windows.Forms.Button NotesEdit;
        private System.Windows.Forms.PictureBox PlaceNameDivider;
        private System.Windows.Forms.PictureBox BestTimeOfYearEndDivider;
        private System.Windows.Forms.PictureBox MustSeeEndDivider;
        private System.Windows.Forms.PictureBox EditAll;
        private System.Windows.Forms.Button PlaceNameEdit;
        private System.Windows.Forms.PictureBox ControlsDivider;
        private System.Windows.Forms.OpenFileDialog openImageDialog;
    }
}

