using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 儲存最多 30 筆有效的完賽秒數。
        private readonly int[] results = new int[30];
        // 記錄目前有效成績的筆數。
        private int count;
        // 記錄讀取到的無效資料筆數。
        private int invalidCount;
        // 記錄檔案是否還有尚未讀取的資料。
        private bool hasUnreadLines;

        private void openButton_Click(object sender, EventArgs e)
        {
            // 使用者取消選檔時，不更改目前畫面。
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            // 先讀入暫存陣列，成功後才更新目前的成績資料。
            int[] newResults = new int[results.Length];
            int newCount = 0;
            int newInvalidCount = 0;
            bool newHasUnreadLines = false;
            StreamReader reader = null;

            try
            {
                reader = File.OpenText(openFileDialog.FileName);
                while (!reader.EndOfStream && newCount < newResults.Length)
                {
                    string line = reader.ReadLine();

                    // 只有 600 到 7200 秒的整數才算有效資料。
                    if (int.TryParse(line, out int seconds)
                        && seconds >= 600 && seconds <= 7200)
                    {
                        newResults[newCount] = seconds;
                        newCount++;
                    }
                    else
                    {
                        newInvalidCount++;
                    }
                }

                // 陣列已存滿且檔案尚未讀完時，記錄未讀資料狀態。
                newHasUnreadLines = newCount == newResults.Length && !reader.EndOfStream;
                reader.Close();
            }
            catch (Exception ex)
            {
                // 讀取失敗時清除畫面，並停用報表輸出。
                CloseAfterError(reader);
                count = 0;
                invalidCount = 0;
                hasUnreadLines = false;
                ResetDisplay();
                MessageBox.Show(this, $"讀取檔案時發生錯誤：{ex.Message}", "讀取失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Array.Copy(newResults, results, newResults.Length);
            count = newCount;
            invalidCount = newInvalidCount;
            hasUnreadLines = newHasUnreadLines;
            // 顯示新檔案的成績與統計結果。
            UpdateDisplay(hasUnreadLines);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // 使用者取消儲存時，不建立報表且保留目前畫面。
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter writer = null;
            try
            {
                int fastest = results[0];
                int slowest = results[0];
                int total = 0;
                int qualified = 0;
                for (int i = 0; i < count; i++)
                {
                    // 逐筆計算總和、最快、最慢及達標人數。
                    total += results[i];
                    if (results[i] < fastest)
                    {
                        fastest = results[i];
                    }
                    if (results[i] > slowest)
                    {
                        slowest = results[i];
                    }
                    if (results[i] <= 1800)
                    {
                        qualified++;
                    }
                }

                double average = (double)total / count;
                writer = File.CreateText(saveFileDialog.FileName);
                // 先寫入統計摘要，再寫入成績明細。
                writer.WriteLine("校園路跑成績報表");
                writer.WriteLine($"有效筆數：{count}");
                writer.WriteLine($"無效筆數：{invalidCount}");
                writer.WriteLine($"尚有未讀資料：{(hasUnreadLines ? "是" : "否")}");
                writer.WriteLine($"最快完賽秒數：{fastest}");
                writer.WriteLine($"最慢完賽秒數：{slowest}");
                writer.WriteLine($"平均完賽秒數：{average:F2}");
                writer.WriteLine($"30 分鐘內完賽人數：{qualified}");
                writer.WriteLine();
                writer.WriteLine("序號,完賽秒數,達標狀態");
                for (int i = 0; i < count; i++)
                {
                    // 明細維持匯入順序，序號從 1 開始。
                    string status = results[i] <= 1800 ? "達標" : "未達標";
                    writer.WriteLine($"{i + 1},{results[i]},{status}");
                }
                writer.Close();
                statusLabel.Text = "報表已儲存。";
            }
            catch (Exception ex)
            {
                // 儲存失敗時保留原本的成績與統計，方便重新選擇位置。
                CloseAfterError(writer);
                MessageBox.Show(this, $"儲存報表時發生錯誤：{ex.Message}", "儲存失敗",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDisplay(bool hasUnreadLines)
        {
            // 每次成功匯入新檔案時，先清除舊畫面。
            ResetDisplay();
            validCountLabel.Text = count.ToString();
            invalidCountLabel.Text = invalidCount.ToString();

            for (int i = 0; i < count; i++)
            {
                resultsListBox.Items.Add(results[i]);
            }

            // 沒有有效成績時，只顯示筆數與提示，其他統計維持破折號。
            if (count == 0)
            {
                statusLabel.Text = "檔案中沒有有效成績。";
                return;
            }

            int fastest = results[0];
            int slowest = results[0];
            int total = 0;
            int qualified = 0;
            for (int i = 0; i < count; i++)
            {
                // 逐筆計算統計值，並將 1800 秒列為達標。
                total += results[i];
                if (results[i] < fastest)
                {
                    fastest = results[i];
                }
                if (results[i] > slowest)
                {
                    slowest = results[i];
                }
                if (results[i] <= 1800)
                {
                    qualified++;
                }
            }
            double average = (double)total / count;

            fastestLabel.Text = fastest.ToString();
            slowestLabel.Text = slowest.ToString();
            averageLabel.Text = average.ToString("F2");
            qualifiedLabel.Text = qualified.ToString();
            SetExportAvailable(true);
            statusLabel.Text = hasUnreadLines
                ? "已存滿 30 筆有效成績，檔案仍有未讀資料。"
                : "成績檔讀取完成。";
        }

        // 已提供，供讀取新檔案時重設畫面。
        private void ResetDisplay()
        {
            resultsListBox.Items.Clear();
            validCountLabel.Text = "—";
            invalidCountLabel.Text = "—";
            fastestLabel.Text = "—";
            slowestLabel.Text = "—";
            averageLabel.Text = "—";
            qualifiedLabel.Text = "—";
            statusLabel.Text = "";
            SetExportAvailable(false);
        }

        // 已提供，供有效筆數改變後切換儲存按鈕的狀態。
        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

        // 已提供。讀寫途中發生例外時，可呼叫本方法收尾。
        private void CloseAfterError(IDisposable file)
        {
            if (file != null)
            {
                try
                {
                    file.Dispose();
                }
                catch (Exception)
                {
                    // 保留原本的讀寫錯誤，由呼叫端顯示。
                }
            }
        }
    }
}
