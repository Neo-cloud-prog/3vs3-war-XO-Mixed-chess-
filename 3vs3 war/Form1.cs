using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using System.Security.Cryptography;

namespace _3vs3_war
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int CountClick = 1;
        enum enTurn { Player1 = 1, Player2 = 2 };
        enum enWinner { Player1 = 1, Player2 = 2, InProgress = 3 };
        struct stGameInfo
        {
            public enTurn Turn;
            public enWinner Winner;
            public int CountRedWin;
            public int CountBlueWin;
            public string RedTurn;
            public string BlueTurn;
        }
        stGameInfo GameInfo;
        private PictureBox PlayerBase = new PictureBox();
        private PictureBox Base = new PictureBox();
        private bool CheckImageMatch(Image imageFromResources, PictureBox pictureBox)
        {
            if (pictureBox.Image != null)
            {
                byte[] imageBytesFromResources;
                byte[] pictureBoxBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    imageFromResources.Save(ms, imageFromResources.RawFormat);
                    imageBytesFromResources = ms.ToArray();
                }
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox.Image.Save(ms, pictureBox.Image.RawFormat);
                    pictureBoxBytes = ms.ToArray();
                }
                return StructuralComparisons.StructuralEqualityComparer.Equals(imageBytesFromResources, pictureBoxBytes);
            } else
            {
                return false;
            }
        }
        private void BlueTurn(PictureBox CurrentBase)
        {
            if (CurrentBase.Image != null)
            {
                if ((CurrentBase == b7 && b5.Image != null && b8.Image != null && b4.Image != null) || (CurrentBase == b8 && b5.Image != null && b7.Image != null && b9.Image != null) || (CurrentBase == b9 && b5.Image != null && b8.Image != null && b6.Image != null) || (CurrentBase == b6 && b5.Image != null && b9.Image != null && b3.Image != null) || (CurrentBase == b3 && b5.Image != null && b2.Image != null && b6.Image != null) || (CurrentBase == b2 && b5.Image != null && b1.Image != null && b3.Image != null) || (CurrentBase == b1 && b5.Image != null && b2.Image != null && b4.Image != null) || (CurrentBase == b4 && b5.Image != null && b7.Image != null && b1.Image != null))
                {
                    MessageBox.Show("You are trapped");
                } else
                {
                    if (CountClick < 2)
                    {
                        PlayerBase = CurrentBase;
                        if (CheckImageMatch(Properties.Resources.blueKing, CurrentBase) || CheckImageMatch(Properties.Resources.blueArmor, CurrentBase) || CheckImageMatch(Properties.Resources.blueSoldier, CurrentBase))
                        {
                            if (CheckImageMatch(Properties.Resources.blueKing, CurrentBase))
                            {
                                GameInfo.BlueTurn = "King";
                                CurrentBase.Tag = "";
                                CountClick++;
                            }
                            else if (CheckImageMatch(Properties.Resources.blueArmor, CurrentBase))
                            {
                                GameInfo.BlueTurn = "Armor";
                                CurrentBase.Tag = "";
                                CountClick++;
                            }
                            else if (CheckImageMatch(Properties.Resources.blueSoldier, CurrentBase))
                            {
                                GameInfo.BlueTurn = "Soldier";
                                CurrentBase.Tag = "";
                                CountClick++;
                            }
                            CurrentBase.Image = null;
                        }
                        else
                        {
                            MessageBox.Show("This is a blue turn please select blue first");
                        }
                    }
                    else
                    {
                        MessageBox.Show("just select one");
                    }
                }
            }
            else
            {
                if (CurrentBase != PlayerBase)
                {
                    if (!String.IsNullOrEmpty(GameInfo.BlueTurn))
                    {
                        Base = CurrentBase;
                        if ((PlayerBase == b2 && (CurrentBase == b1 || CurrentBase == b2 || CurrentBase == b3)) || (PlayerBase == b1 && (CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b2)) || (PlayerBase == b3 && (CurrentBase == b6 || CurrentBase == b5 || CurrentBase == b2)) || (PlayerBase == b5 && (CurrentBase == b1 || CurrentBase == b2 || CurrentBase == b3 || CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b6 || CurrentBase == b7 || CurrentBase == b8 || CurrentBase == b9)) || (PlayerBase == b6 && (CurrentBase == b9 || CurrentBase == b3 || CurrentBase == b5)) || (PlayerBase == b4 && (CurrentBase == b1 || CurrentBase == b7 || CurrentBase == b5)) || (PlayerBase == b7 && (CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b8)) || (PlayerBase == b8 && (CurrentBase == b5 || CurrentBase == b7 || CurrentBase == b9)) || (PlayerBase == b9 && (CurrentBase == b6 || CurrentBase == b5 || CurrentBase == b8)))
                        {
                            if (GameInfo.BlueTurn == "King")
                            {
                                CurrentBase.Image = Properties.Resources.blueKing;
                                CurrentBase.Tag = "blue";
                                GameInfo.Turn = enTurn.Player2;
                                lbTurn.Text = "Player 2";
                            }
                            else if (GameInfo.BlueTurn == "Armor")
                            {
                                CurrentBase.Image = Properties.Resources.blueArmor;
                                CurrentBase.Tag = "blue";
                                GameInfo.Turn = enTurn.Player2;
                                lbTurn.Text = "Player 2";
                            }
                            else if (GameInfo.BlueTurn == "Soldier")
                            {
                                if (CurrentBase == b9 || CurrentBase == b7)
                                {
                                    pnlBlue.Visible = true;
                                    CurrentBase.Tag = "blue";
                                    GameInfo.Turn = enTurn.Player2;
                                    lbTurn.Text = "Player 2";
                                    GameInfo.BlueTurn = "";
                                    CountClick = 1;
                                    return;
                                }
                                if (CurrentBase == b8)
                                {
                                    CurrentBase.Image = Properties.Resources.blueKing;
                                    CurrentBase.Tag = "blue";
                                    GameInfo.Turn = enTurn.Player2;
                                    lbTurn.Text = "Player 2";
                                    BlueWin();
                                } else
                                {
                                    CurrentBase.Image = Properties.Resources.blueSoldier;
                                    CurrentBase.Tag = "blue";
                                    GameInfo.Turn = enTurn.Player2;
                                    lbTurn.Text = "Player 2";
                                }
                            }
                            GameInfo.BlueTurn = "";
                            CountClick = 1;
                        } else
                        {
                            MessageBox.Show("Just one step");
                        }
                    }
                    else
                    {
                        MessageBox.Show("please select blue first");
                    }
                }
                else
                {
                    MessageBox.Show("you are playe in the same base change base");
                }
            }
        }
        private void RedTurn(PictureBox CurrentBase)
        {
            if (CurrentBase.Image != null)
            {
                if ((CurrentBase == b7 && b5.Image != null && b8.Image != null && b4.Image != null) || (CurrentBase == b8 && b5.Image != null && b7.Image != null && b9.Image != null) || (CurrentBase == b9 && b5.Image != null && b8.Image != null && b6.Image != null) || (CurrentBase == b6 && b5.Image != null && b9.Image != null && b3.Image != null) || (CurrentBase == b3 && b5.Image != null && b2.Image != null && b6.Image != null) || (CurrentBase == b2 && b5.Image != null && b1.Image != null && b3.Image != null) || (CurrentBase == b1 && b5.Image != null && b2.Image != null && b4.Image != null) || (CurrentBase == b4 && b5.Image != null && b7.Image != null && b1.Image != null))
                {
                    MessageBox.Show("You are trapped");
                } else
                {
                    if (CountClick < 2)
                    {
                        PlayerBase = CurrentBase;
                        if (CheckImageMatch(Properties.Resources.redKing, CurrentBase) || CheckImageMatch(Properties.Resources.redArmor, CurrentBase) || CheckImageMatch(Properties.Resources.redSoldier, CurrentBase))
                        {
                            if (CheckImageMatch(Properties.Resources.redKing, CurrentBase))
                            {
                                GameInfo.RedTurn = "King";
                                CurrentBase.Tag = "";
                                CountClick++;
                            }
                            else if (CheckImageMatch(Properties.Resources.redArmor, CurrentBase))
                            {
                                GameInfo.RedTurn = "Armor";
                                CurrentBase.Tag = "";
                                CountClick++;
                            }
                            else if (CheckImageMatch(Properties.Resources.redSoldier, CurrentBase))
                            {
                                if (CurrentBase == b2)
                                {
                                    GameInfo.RedTurn = "King";
                                    CurrentBase.Tag = "";
                                    CountClick++;
                                    RedWin();
                                }
                                else
                                {
                                    GameInfo.RedTurn = "Soldier";
                                    CurrentBase.Tag = "";
                                    CountClick++;
                                }
                            }
                            CurrentBase.Image = null;
                        }
                        else
                        {
                            MessageBox.Show("This is a red turn please select red first");
                        }
                    }
                    else
                    {
                        MessageBox.Show("just select one");
                    }
                }
            }
            else
            {
                if (CurrentBase != PlayerBase)
                {
                    if (!String.IsNullOrEmpty(GameInfo.RedTurn))
                    {
                        Base = CurrentBase;
                        if ((PlayerBase == b2 && (CurrentBase == b1 || CurrentBase == b2 || CurrentBase == b3)) || (PlayerBase == b1 && (CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b2)) || (PlayerBase == b3 && (CurrentBase == b6 || CurrentBase == b5 || CurrentBase == b2)) || (PlayerBase == b5 && (CurrentBase == b1 || CurrentBase == b2 || CurrentBase == b3 || CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b6 || CurrentBase == b7 || CurrentBase == b8 || CurrentBase == b9)) || (PlayerBase == b6 && (CurrentBase == b9 || CurrentBase == b3 || CurrentBase == b5)) || (PlayerBase == b4 && (CurrentBase == b1 || CurrentBase == b7 || CurrentBase == b5)) || (PlayerBase == b7 && (CurrentBase == b4 || CurrentBase == b5 || CurrentBase == b8)) || (PlayerBase == b8 && (CurrentBase == b5 || CurrentBase == b7 || CurrentBase == b9)) || (PlayerBase == b9 && (CurrentBase == b6 || CurrentBase == b5 || CurrentBase == b8)))
                        {
                            if (GameInfo.RedTurn == "King")
                            {
                                CurrentBase.Image = Properties.Resources.redKing;
                                CurrentBase.Tag = "red";
                                GameInfo.Turn = enTurn.Player1;
                                lbTurn.Text = "Player 1";
                            }
                            else if (GameInfo.RedTurn == "Armor")
                            {
                                CurrentBase.Image = Properties.Resources.redArmor;
                                CurrentBase.Tag = "red";
                                GameInfo.Turn = enTurn.Player1;
                                lbTurn.Text = "Player 1";
                            }
                            else if (GameInfo.RedTurn == "Soldier")
                            {
                                if (CurrentBase == b1 || CurrentBase == b3)
                                {
                                    pnlRed.Visible = true;
                                    CurrentBase.Tag = "red";
                                    GameInfo.Turn = enTurn.Player1;
                                    lbTurn.Text = "Player 1";
                                    GameInfo.RedTurn = "";
                                    CountClick = 1;
                                    return;
                                }
                                if (CurrentBase == b2)
                                {
                                    CurrentBase.Image = Properties.Resources.redKing;
                                } else
                                {
                                    CurrentBase.Image = Properties.Resources.redSoldier;
                                    CurrentBase.Tag = "red";
                                    GameInfo.Turn = enTurn.Player1;
                                    lbTurn.Text = "Player 1";
                                }
                            }
                            GameInfo.RedTurn = "";
                            CountClick = 1;
                        }
                        else
                        {
                            MessageBox.Show("Just one step");
                        }
                    }
                    else
                    {
                        MessageBox.Show("please select red first");
                    }
                } else
                {
                    MessageBox.Show("you are playe in the same base change base");
                }
            }
        }
        private void ToggelTurn(PictureBox CurrentBase)
        {
            switch (GameInfo.Turn)
            {
                case enTurn.Player1:
                    BlueTurn(CurrentBase);
                    break;
                case enTurn.Player2:
                    RedTurn(CurrentBase);
                    break;
            }
        }
        private enWinner CheckWinner(PictureBox b1, PictureBox b2, PictureBox b3)
        {
            if (!String.IsNullOrEmpty(b1.Tag?.ToString()) && !String.IsNullOrEmpty(b2.Tag?.ToString()) && !String.IsNullOrEmpty(b3.Tag?.ToString()))
            {
                if (b1.Tag?.ToString() == "blue" && b2.Tag?.ToString() == "blue" && b3.Tag?.ToString() == "blue")
                {
                    GameInfo.Winner = enWinner.Player1;
                }
                else if (b1.Tag?.ToString() == "red" && b2.Tag?.ToString() == "red" && b3.Tag?.ToString() == "red")
                {
                    GameInfo.Winner = enWinner.Player2;
                }
                else
                {
                    GameInfo.Winner = enWinner.InProgress;
                }
            }
            return GameInfo.Winner;
        }
        private void BlueWin()
        {
            PictureBox[] bases = { b1, b2, b3, b4, b5, b6, b7, b8, b9 };
            MessageBox.Show("Blue win");
            for (int i = 0; i < bases.Length; i++)
            {
                bases[i].Enabled = false;
            }
            lbWinner.Text = "Player 1";
            picWinner.Visible = true;
            picWinner.Image = Properties.Resources.blueWinner;
            GameInfo.CountBlueWin++;
            lbCountBlueWin.Text = GameInfo.CountBlueWin.ToString();
        }
        private void RedWin()
        {
            PictureBox[] bases = { b1, b2, b3, b4, b5, b6, b7, b8, b9 };
            MessageBox.Show("Red win");
            lbWinner.Text = "Player 2";
            for (int i = 0; i < bases.Length; i++)
            {
                bases[i].Enabled = false;
            }
            picWinner.Visible = true;
            picWinner.Image = Properties.Resources.redWinner;
            GameInfo.CountRedWin++;
            lbCountRedWin.Text = GameInfo.CountRedWin.ToString();
        }
        private void DetectWinner()
        {
            if ((CheckImageMatch(Properties.Resources.redKing, b8) && CheckImageMatch(Properties.Resources.blueKing, b5) && !CheckImageMatch(Properties.Resources.blueArmor, b2)) || (CheckImageMatch(Properties.Resources.redKing, b7) && CheckImageMatch(Properties.Resources.blueKing, b4) && !CheckImageMatch(Properties.Resources.blueArmor, b1)) || (CheckImageMatch(Properties.Resources.redKing, b9) && CheckImageMatch(Properties.Resources.blueKing, b6) && !CheckImageMatch(Properties.Resources.blueArmor, b3)) || (CheckImageMatch(Properties.Resources.redKing, b9) && CheckImageMatch(Properties.Resources.blueKing, b5) && !CheckImageMatch(Properties.Resources.blueArmor, b1)) || (CheckImageMatch(Properties.Resources.redKing, b7) && CheckImageMatch(Properties.Resources.blueKing, b5) && !CheckImageMatch(Properties.Resources.blueArmor, b3)) || (CheckImageMatch(Properties.Resources.redKing, b4) && CheckImageMatch(Properties.Resources.blueKing, b5) && !CheckImageMatch(Properties.Resources.blueArmor, b6)) || (CheckImageMatch(Properties.Resources.redKing, b6) && CheckImageMatch(Properties.Resources.blueKing, b5) && !CheckImageMatch(Properties.Resources.blueArmor, b4)))
            {
                RedWin();
                return;
            }
            if ((CheckImageMatch(Properties.Resources.blueKing, b2) && CheckImageMatch(Properties.Resources.redKing, b5) && !CheckImageMatch(Properties.Resources.redArmor, b8)) || (CheckImageMatch(Properties.Resources.blueKing, b1) && CheckImageMatch(Properties.Resources.redKing, b4) && !CheckImageMatch(Properties.Resources.redArmor, b7)) || (CheckImageMatch(Properties.Resources.blueKing, b3) && CheckImageMatch(Properties.Resources.redKing, b6) && !CheckImageMatch(Properties.Resources.redArmor, b9)) || (CheckImageMatch(Properties.Resources.blueKing, b3) && CheckImageMatch(Properties.Resources.redKing, b5) && !CheckImageMatch(Properties.Resources.redArmor, b7)) || (CheckImageMatch(Properties.Resources.blueKing, b1) && CheckImageMatch(Properties.Resources.redKing, b5) && !CheckImageMatch(Properties.Resources.redArmor, b9)) || (CheckImageMatch(Properties.Resources.blueKing, b4) && CheckImageMatch(Properties.Resources.redKing, b5) && !CheckImageMatch(Properties.Resources.redArmor, b6)) || (CheckImageMatch(Properties.Resources.blueKing, b6) && CheckImageMatch(Properties.Resources.redKing, b5) && !CheckImageMatch(Properties.Resources.redArmor, b4)))
            {
                BlueWin();
                return;
            }
            if (CheckWinner(b1, b5, b9) == enWinner.Player1 || CheckWinner(b7, b5, b3) == enWinner.Player1 || CheckWinner(b8, b5, b2) == enWinner.Player1 || CheckWinner(b4, b5, b6) == enWinner.Player1 || CheckWinner(b7, b8, b9) == enWinner.Player1)
            {
                BlueWin();
                return;
            }
            if (CheckWinner(b1, b5, b9) == enWinner.Player2 || CheckWinner(b7, b5, b3) == enWinner.Player2 || CheckWinner(b8, b5, b2) == enWinner.Player2 || CheckWinner(b4, b5, b6) == enWinner.Player2 || CheckWinner(b1, b2, b3) == enWinner.Player2)
            {
                RedWin();
                return;
            }
        }
        private void RestartGame()
        {
            GameInfo.Turn = enTurn.Player1;
            lbTurn.Text = "Player 1";
            GameInfo.Winner = enWinner.InProgress;
            lbWinner.Text = "Progress";
            picWinner.Visible = false;
            PictureBox[] bases = { b1, b2, b3, b4, b5, b6, b7, b8, b9 };
            for (int i = 0; i < bases.Length; i++)
            {
                bases[i].Image = null;
                bases[i].Enabled = true;
                bases[i].Tag = "";
            }
            b1.Image = Properties.Resources.blueArmor;
            b2.Image = Properties.Resources.blueKing;
            b3.Image = Properties.Resources.blueSoldier;
            b7.Image = Properties.Resources.redArmor;
            b8.Image = Properties.Resources.redKing;
            b9.Image = Properties.Resources.redSoldier;
            GameInfo.BlueTurn = "";
            GameInfo.RedTurn = "";
            CountClick = 1;
        }
        private void ChangeImage(PictureBox CurrentBase)
        {
            ToggelTurn(CurrentBase);
            DetectWinner();
        }
        private void b_Click(object sender, EventArgs e)
        {
            PictureBox CurrentBase = (PictureBox)sender;
            ChangeImage(CurrentBase);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            GameInfo.Turn = enTurn.Player1;
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
        private void picBlueArmor_Click(object sender, EventArgs e)
        {
            pnlBlue.Visible = false;
            if (Base == b9 || Base == b7)
            {
                Base.Image = Properties.Resources.blueArmor;
            }
        }
        private void picBlueKing_Click(object sender, EventArgs e)
        {
            pnlBlue.Visible = false;
            if (Base == b9 || Base == b7)
            {
                Base.Image = Properties.Resources.blueKing;
            }
        }
        private void picSoldier_Click(object sender, EventArgs e)
        {
            pnlBlue.Visible = false;
            if (Base == b9 || Base == b7)
            {
                Base.Image = Properties.Resources.blueSoldier;
            }
        }
        private void picRedArmore_Click(object sender, EventArgs e)
        {
            pnlRed.Visible = false;
            if (Base == b1 || Base == b3)
            {
                Base.Image = Properties.Resources.redArmor;
            }
        }
        private void picRedKing_Click(object sender, EventArgs e)
        {
            pnlRed.Visible = false;
            if (Base == b1 || Base == b3)
            {
                Base.Image = Properties.Resources.redKing;
            }
        }
        private void picRedSoldier_Click(object sender, EventArgs e)
        {
            pnlRed.Visible = false;
            if (Base == b1 || Base == b3)
            {
                Base.Image = Properties.Resources.redSoldier;
            }
        }
    }
}
