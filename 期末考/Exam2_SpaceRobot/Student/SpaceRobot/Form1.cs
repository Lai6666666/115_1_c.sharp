using System;
using System.Windows.Forms;

namespace SpaceRobot
{
    public partial class Form1 : Form
    {
        // 遊戲初始狀態：12 點能量、0 顆水晶，掃描器未充能。
        private int energy = 12;
        private int crystals = 0;
        private bool scannerCharged = false;

        // 用來產生挑戰路線的骰子點數。
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        // 安全路線按鈕傳入路線代號 1。
        private void safeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(1);
        }

        // 挑戰路線按鈕傳入路線代號 2。
        private void challengeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(2);
        }

        // 將遊戲恢復為初始狀態。
        private void restartButton_Click(object sender, EventArgs e)
        {
            energy = 12;
            crystals = 0;
            scannerCharged = false;
            readyPictureBox.Visible = true;
            safePictureBox.Visible = false;
            challengePictureBox.Visible = false;
            messageLabel.Text = "請選擇一條路線。";
            SetRouteButtonsEnabled(true);
            UpdateStatus();
        }

        private void PlayTurn(int route)
        {
            // 記錄回合開始時的充能狀態，並依路線決定能量消耗。
            bool wasCharged = scannerCharged;
            int cost = route == 1 ? 2 : (wasCharged ? 3 : 4);

            // 能量不足時不執行回合，也不擲骰。
            if (energy < cost)
            {
                messageLabel.Text = $"能量不足，需要 {cost} 點能量。";
                return;
            }

            // 安全路線不擲骰，挑戰路線才產生 1 到 6 的點數。
            int roll = route == 2 ? random.Next(1, 7) : 0;
            int reward = GetReward(route, wasCharged, roll);
            ApplyTurn(cost, reward, ref energy, ref crystals);

            if (route == 1)
            {
                // 走安全路線會讓掃描器充能，並顯示安全路線圖片。
                scannerCharged = true;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = true;
                challengePictureBox.Visible = false;
                messageLabel.Text = "安全路線完成，獲得 4 顆水晶。";
            }
            else
            {
                // 挑戰路線結束後掃描器會變成未充能。
                scannerCharged = false;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = false;
                challengePictureBox.Visible = true;
                messageLabel.Text = $"挑戰路線擲出 {roll} 點，本回合獲得 {reward} 顆水晶。";
            }

            UpdateStatus();

            // 先判斷是否達成水晶目標，再判斷能量是否不足。
            if (crystals >= 44)
            {
                messageLabel.Text += " 過關！";
                SetRouteButtonsEnabled(false);
            }
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足，闖關失敗。";
                SetRouteButtonsEnabled(false);
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            // 安全路線固定獲得 4 顆水晶。
            if (route == 1)
            {
                return 4;
            }

            // 挑戰路線的基礎水晶取決於回合開始時是否充能。
            int reward = wasCharged ? 18 : 9;
            if (roll <= 2)
            {
                // 骰子為 1 或 2 時減少 3 顆水晶。
                reward -= 3;
            }
            else if (roll == 6)
            {
                // 骰子為 6 時增加 4 顆水晶。
                reward += 4;
            }

            return reward;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            // 依本回合結果更新能量與水晶欄位。
            energy -= cost;
            crystals += reward;
        }

        // 專案提供這個方法來顯示目前的能量、水晶及掃描器狀態。
        private void UpdateStatus()
        {
            energyLabel.Text = energy.ToString();
            crystalsLabel.Text = crystals.ToString();
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        // 專案提供這個方法來切換兩個路線按鈕的可用狀態。
        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
        }

    }
}
