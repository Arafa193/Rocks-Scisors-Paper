using Rocks_Scisors_Paper.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rocks_Scisors_Paper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        
       enum Choice
        {
            Rock = 1, Scisors = 2, Paper = 3,None=4
        }
        enum Winner
        {
            Player = 1, Computer = 2, Draw = 3,None=4
        }
        class Round
        {
            public Choice PlayerChoice;
            public Choice ComputerChoice;
            public Winner RoundWinner;
            public int Roundnumber;

        }
        class GameResult

        {
            public int numberofRounds=0;
            public int PlayerWins=0;
            public int ComputerWins=0;
            public int Draws=0;
           public int roundnumber=0;
            public Winner FinalWinner;
        }
        GameResult Game = new GameResult();
        int RoundCounter = 0;
        int Drawstime = 0;
        Choice ComputerChoice()
        {
            Random rand = new Random();
            int choice = rand.Next(1, 4);
            ComputerChoiceDesign((Choice)choice);
            return (Choice)choice;
        }
        void ComputerChoiceDesign(Choice ComputerChoice)
        {
            switch (ComputerChoice)
            {
                case Choice.Rock:
                    pb_Computer.Image = Resources.Rocks;
                    btn_Rocks.BackColor = Color.Red;
                    txt_Computer_choice.Text = "Rock";
                    break;
                case Choice.Paper:
                    pb_Computer.Image = Resources.Paper;
                    btn_Paper.BackColor = Color.Red;
                    txt_Computer_choice.Text = "Paper";
                    break;
                case Choice.Scisors:
                    pb_Computer.Image = Resources.Scisors;
                    btn_Scisor.BackColor = Color.Red;
                    txt_Computer_choice.Text = "Scisors";
                    break;
            }
        }
       

       Winner RoundResult(Choice PlayerChoice, Choice ComputerChoice,Round round,GameResult Game)
        {
           // Round round = new Round();

            if (PlayerChoice == ComputerChoice)
            {
                txt_Round_Winner.Text = "Draw";
               round.RoundWinner = Winner.Draw;
               // Drawstime++;
                 Game.Draws++;
                 txt_Draw_Time.Text = Game.Draws.ToString();
                this.BackColor = Color.YellowGreen;
                return Winner.Draw;
            }
            else if (PlayerChoice == Choice.Rock && ComputerChoice == Choice.Scisors || PlayerChoice == Choice.Paper && ComputerChoice == Choice.Rock || PlayerChoice == Choice.Scisors && ComputerChoice == Choice.Paper)
            {
                txt_Round_Winner.Text = "Player";
                 round.RoundWinner = Winner.Player;
                 Game.PlayerWins++;
                 txt_Player_Wins.Text = Game.PlayerWins.ToString();
                this.BackColor = Color.Green;
                return Winner.Player;

            }
            else
            {
                txt_Round_Winner.Text = "Computer";
                 round.RoundWinner = Winner.Computer;
                 Game.ComputerWins++;
                txt_Computer_Wins.Text =Game.ComputerWins.ToString();
                this.BackColor = Color.Red;
                return Winner.Computer;


            }
            // round.PlayerChoice = PlayerChoice;
            // round.ComputerChoice = ComputerChoice;
            // round = new Round();
            // txt_Round_Winner.Text = "";
            //txt_Computer_Choice.Text = "";
            //txt_Round_Winner.Text = "";
            // round.RoundWinner = Winner.Draw;
        }
        Winner FinalWinner()
        {
            if(Game.PlayerWins>Game.ComputerWins)
            {
                Game.FinalWinner = Winner.Player;
                txt_final_Winner.Text = "Player";
                return Winner.Player;
            }
            else if(Game.PlayerWins<Game.ComputerWins)
            {
                Game.FinalWinner = Winner.Computer;
                txt_final_Winner.Text = "Computer";
                return Winner.Computer;
            }
            else
            {
                Game.FinalWinner = Winner.Draw;
                txt_final_Winner.Text = "Draw";
                return Winner.Draw;
            }

        }
       
       void MainGame( Round round,GameResult Game)
        {
           // GameResult Game = new GameResult();
           
           // round.Roundnumber = 1;
            if (string.IsNullOrWhiteSpace(Txt_Number_Of_Round.Text))
            {
                MessageBox.Show("Please enter the number of round fild and Press Play","Start Game");
                
                DisabledButton(chk_Paper, chk_Roks, chk_Scisor);
                RestartButton();
                return;
            }
            Game.numberofRounds = Convert.ToInt32(Txt_Number_Of_Round.Text);
            
           if(Game.roundnumber<=Game.numberofRounds)
            {

                RoundResult(ComputerChoice(), round.PlayerChoice, round, Game);
                // MessageBox.Show("Round"+Round);

                txt_Round_Number.Text = Game.roundnumber.ToString();
                

                    RestartButton();
               if(Game.roundnumber==Game.numberofRounds)
                {
                    FinalWinner();
                    MessageBox.Show("Game Over", FinalWinner().ToString() + " Win");
                    Txt_Number_Of_Round.Text = "";
                    this.BackColor = Color.Black;
                    RestartGame();
                    Restartround();
                }
            }
         
    {

    }
        }


        private void chk_Roks_Click(object sender, EventArgs e)
        {
            Round round = new Round();
             Game.roundnumber++;
            round.PlayerChoice = Choice.Rock;
            pb_Player.Image = Resources.Rocks;
            txt_Player_Choice.Text = "Rock";
            chk_Roks.BackColor = Color.Green;

           // RoundCounter++;
             MainGame(round, Game);
            // RoundResult(PlayerChoice(), ComputerChoice(),Game);
        }

        private void chk_Scisor_Click(object sender, EventArgs e)
        {
            Round round = new Round();
            round.PlayerChoice = Choice.Scisors;
            pb_Player.Image = Resources.Scisors;
            txt_Player_Choice.Text = "Scisor";
            chk_Scisor.BackColor = Color.Green;
             Game.roundnumber++;
            //RoundCounter++;
             MainGame(round, Game);
            // RoundResult(PlayerChoice(), ComputerChoice(),Game);
        }

        private void chk_Paper_Click(object sender, EventArgs e)
        {
            Round round = new Round();
             Game.roundnumber++;
            round.PlayerChoice = Choice.Paper;
            pb_Player.Image = Resources.Paper;
            txt_Player_Choice.Text = "Paper";
            chk_Paper.BackColor = Color.Green;
            RoundCounter++;
            MainGame(round, Game);
            // RoundResult(PlayerChoice(), ComputerChoice(),Game);
        }
        void RestartButton()
        {
            chk_Roks.BackColor = Color.Khaki;
            chk_Scisor.BackColor = Color.Khaki;
            chk_Paper.BackColor = Color.Khaki;

            btn_Paper.BackColor = Color.Khaki;
            btn_Rocks.BackColor = Color.Khaki;
            btn_Scisor.BackColor = Color.Khaki;
            //this.BackColor = Color.Black;
        }
        void Restartround()
        {
            txt_Computer_choice.Text = "";
            txt_Player_Choice.Text = "";
            txt_Round_Winner.Text = "";

        }
        void RestartGame()
        {
            Game.ComputerWins = 0;
            txt_Computer_Wins.Text = "0";
            Game.PlayerWins = 0;
            txt_Player_Wins.Text = "0";
            Game.Draws = 0;
            txt_Draw_Time.Text = "0";
            Game.FinalWinner = Winner.None;
            txt_final_Winner.Text = "No one";
            Game.roundnumber = 0;
            txt_Round_Number.Text = "";
        }
        void DisabledButton(Button bt1, Button bt2, Button bt3)
        {
            bt1.Enabled = false;
            bt2.Enabled = false;
            bt3.Enabled = false;
        }
        void EnableButton(Button bt1,Button bt2,Button bt3)
        {
            bt1.Enabled = true;
            bt2.Enabled = true;
            bt3.Enabled = true;
        }

        private void btn_Pass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Txt_Number_Of_Round.Text))
            {
                MessageBox.Show("Please enter the number of round fild and Press Play", "Start Game");
                
                return;
            }
            //GameResult Game = new GameResult();
            RestartButton();
            EnableButton(chk_Roks, chk_Scisor, chk_Paper);

            pb_Computer.Image = Resources.Paper;
            pb_Player.Image = Resources.Paper;
            this.BackColor = Color.Black;
            
            Game.numberofRounds = Convert.ToInt32(Txt_Number_Of_Round.Text);
            // Txt_Number_Of_Round.Text = "";

            Restartround();
            RestartGame();
        }

      
    }
   
}
