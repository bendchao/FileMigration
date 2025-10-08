namespace FileMigration
{
    public partial class Form1 : Form
    {
        // 源文件夹路径
        private string? _desktopPath;

        private string? _documentsPath;
        private string? _favoritesPath;

        public Form1()
        {
            InitializeComponent();
            InitializePaths();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // 设置窗口标题和大小
            this.Text = "Windows 文件夹迁移工具";
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 创建并设置控件
            // 源文件夹区域
            GroupBox sourceGroup = new GroupBox
            {
                Text = "源文件夹",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(540, 120)
            };

            // 桌面路径标签
            Label desktopLabel = new Label
            {
                Text = "桌面:",
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(50, 20)
            };

            Label desktopPathLabel = new Label
            {
                Text = _desktopPath,
                Location = new System.Drawing.Point(80, 30),
                Size = new System.Drawing.Size(430, 20),
                AutoEllipsis = true
            };

            // 文档路径标签
            Label documentsLabel = new Label
            {
                Text = "文档:",
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(50, 20)
            };

            Label documentsPathLabel = new Label
            {
                Text = _documentsPath,
                Location = new System.Drawing.Point(80, 60),
                Size = new System.Drawing.Size(430, 20),
                AutoEllipsis = true
            };

            // 收藏夹路径标签
            Label favoritesLabel = new Label
            {
                Text = "收藏夹:",
                Location = new System.Drawing.Point(20, 90),
                Size = new System.Drawing.Size(50, 20)
            };

            Label favoritesPathLabel = new Label
            {
                Text = _favoritesPath,
                Location = new System.Drawing.Point(80, 90),
                Size = new System.Drawing.Size(430, 20),
                AutoEllipsis = true
            };

            // 添加到源文件夹组
            sourceGroup.Controls.Add(desktopLabel);
            sourceGroup.Controls.Add(desktopPathLabel);
            sourceGroup.Controls.Add(documentsLabel);
            sourceGroup.Controls.Add(documentsPathLabel);
            sourceGroup.Controls.Add(favoritesLabel);
            sourceGroup.Controls.Add(favoritesPathLabel);

            // 目标文件夹区域
            GroupBox targetGroup = new GroupBox
            {
                Text = "目标位置",
                Location = new System.Drawing.Point(20, 150),
                Size = new System.Drawing.Size(540, 80)
            };

            // 目标路径标签
            Label targetLabel = new Label
            {
                Text = "目标盘符:",
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(60, 20)
            };

            // 目标路径文本框
            TextBox targetPathTextBox = new TextBox
            {
                Name = "targetPathTextBox",
                Location = new System.Drawing.Point(90, 30),
                Size = new System.Drawing.Size(350, 21)
            };

            // 浏览按钮
            Button browseButton = new Button
            {
                Text = "浏览...",
                Location = new System.Drawing.Point(450, 28),
                Size = new System.Drawing.Size(75, 25)
            };
            browseButton.Click += (sender, e) =>
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "选择目标文件夹";
                    dialog.ShowNewFolderButton = true;

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        targetPathTextBox.Text = dialog.SelectedPath;
                    }
                }
            };

            // 添加到目标文件夹组
            targetGroup.Controls.Add(targetLabel);
            targetGroup.Controls.Add(targetPathTextBox);
            targetGroup.Controls.Add(browseButton);

            // 选项区域
            GroupBox optionsGroup = new GroupBox
            {
                Text = "迁移选项",
                Location = new System.Drawing.Point(20, 240),
                Size = new System.Drawing.Size(540, 60)
            };

            // 桌面复选框
            CheckBox desktopCheckBox = new CheckBox
            {
                Text = "迁移桌面",
                Location = new System.Drawing.Point(20, 25),
                Size = new System.Drawing.Size(100, 20),
                Checked = true
            };
            desktopCheckBox.Name = "desktopCheckBox";

            // 文档复选框
            CheckBox documentsCheckBox = new CheckBox
            {
                Text = "迁移文档",
                Location = new System.Drawing.Point(150, 25),
                Size = new System.Drawing.Size(100, 20),
                Checked = true
            };
            documentsCheckBox.Name = "documentsCheckBox";

            // 收藏夹复选框
            CheckBox favoritesCheckBox = new CheckBox
            {
                Text = "迁移收藏夹",
                Location = new System.Drawing.Point(280, 25),
                Size = new System.Drawing.Size(100, 20),
                Checked = true
            };
            favoritesCheckBox.Name = "favoritesCheckBox";

            // 添加到选项组
            optionsGroup.Controls.Add(desktopCheckBox);
            optionsGroup.Controls.Add(documentsCheckBox);
            optionsGroup.Controls.Add(favoritesCheckBox);

            // 迁移按钮
            Button migrateButton = new Button
            {
                Text = "开始迁移",
                Location = new System.Drawing.Point(450, 310),
                Size = new System.Drawing.Size(100, 30)
            };
            migrateButton.Click += (sender, e) =>
            {
                string targetPath = ((TextBox)targetGroup.Controls["targetPathTextBox"]).Text;
                bool migrateDesktop = ((CheckBox)optionsGroup.Controls["desktopCheckBox"]).Checked;
                bool migrateDocuments = ((CheckBox)optionsGroup.Controls["documentsCheckBox"]).Checked;
                bool migrateFavorites = ((CheckBox)optionsGroup.Controls["favoritesCheckBox"]).Checked;

                StartMigration(targetPath, migrateDesktop, migrateDocuments, migrateFavorites);
            };

            // 状态标签
            Label statusLabel = new Label
            {
                Text = "就绪",
                Location = new System.Drawing.Point(20, 315),
                Size = new System.Drawing.Size(400, 20),
                Name = "statusLabel"
            };

            // 添加所有控件到主窗口
            this.Controls.Add(sourceGroup);
            this.Controls.Add(targetGroup);
            this.Controls.Add(optionsGroup);
            this.Controls.Add(migrateButton);
            this.Controls.Add(statusLabel);
        }

        private void InitializePaths()
        {
            // 获取当前用户的特殊文件夹路径
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            _documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            _favoritesPath = Environment.GetFolderPath(Environment.SpecialFolder.Favorites);
        }

        private void StartMigration(string targetPath, bool migrateDesktop, bool migrateDocuments, bool migrateFavorites)
        {
            if (string.IsNullOrEmpty(targetPath))
            {
                ShowStatus("请选择目标文件夹", false);
                return;
            }

            if (!Directory.Exists(targetPath))
            {
                ShowStatus("目标文件夹不存在", false);
                return;
            }

            if (!migrateDesktop && !migrateDocuments && !migrateFavorites)
            {
                ShowStatus("请至少选择一个要迁移的项目", false);
                return;
            }

            try
            {
                ShowStatus("开始迁移...", true);

                // 创建迁移根目录
                string migrationRoot = Path.Combine(targetPath, "WindowsMigration_" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                Directory.CreateDirectory(migrationRoot);

                int totalFiles = 0;
                int copiedFiles = 0;

                // 迁移桌面
                if (migrateDesktop && Directory.Exists(_desktopPath))
                {
                    ShowStatus("正在迁移桌面...", true);
                    string targetDesktop = Path.Combine(migrationRoot, "Desktop");
                    var result = CopyDirectory(_desktopPath, targetDesktop);
                    totalFiles += result.Total;
                    copiedFiles += result.Copied;
                }

                // 迁移文档
                if (migrateDocuments && Directory.Exists(_documentsPath))
                {
                    ShowStatus("正在迁移文档...", true);
                    string targetDocuments = Path.Combine(migrationRoot, "Documents");
                    var result = CopyDirectory(_documentsPath, targetDocuments);
                    totalFiles += result.Total;
                    copiedFiles += result.Copied;
                }

                // 迁移收藏夹
                if (migrateFavorites && Directory.Exists(_favoritesPath))
                {
                    ShowStatus("正在迁移收藏夹...", true);
                    string targetFavorites = Path.Combine(migrationRoot, "Favorites");
                    var result = CopyDirectory(_favoritesPath, targetFavorites);
                    totalFiles += result.Total;
                    copiedFiles += result.Copied;
                }

                ShowStatus($"迁移完成。成功复制 {copiedFiles}/{totalFiles} 个文件到 {migrationRoot}", true);
                MessageBox.Show($"迁移完成。\n成功复制 {copiedFiles}/{totalFiles} 个文件\n目标位置: {migrationRoot}",
                              "迁移完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStatus($"迁移失败: {ex.Message}", false);
                MessageBox.Show($"迁移过程中发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (int Total, int Copied) CopyDirectory(string sourceDir, string targetDir)
        {
            int totalFiles = 0;
            int copiedFiles = 0;

            // 创建目标目录
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            // 复制文件
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                totalFiles++;
                string fileName = Path.GetFileName(file);
                string targetFile = Path.Combine(targetDir, fileName);

                try
                {
                    File.Copy(file, targetFile, true);
                    copiedFiles++;
                }
                catch (Exception ex)
                {
                    ShowStatus($"无法复制文件 {fileName}: {ex.Message}", false);
                }
            }

            // 递归复制子目录
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string subDirName = Path.GetFileName(subDir);
                string targetSubDir = Path.Combine(targetDir, subDirName);

                var subResult = CopyDirectory(subDir, targetSubDir);
                totalFiles += subResult.Total;
                copiedFiles += subResult.Copied;
            }

            return (totalFiles, copiedFiles);
        }

        private void ShowStatus(string message, bool isNormal)
        {
            if (this.Controls["statusLabel"] is Label statusLabel)
            {
                statusLabel.Text = message;
                statusLabel.ForeColor = isNormal ? System.Drawing.Color.Black : System.Drawing.Color.Red;
            }
            Application.DoEvents(); // 更新UI
        }
    }
}