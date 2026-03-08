using System.Threading;
using static System.Reflection.Metadata.BlobBuilder;

namespace CarDrive
{
    public partial class Form1 : Form
    {

        List<Bomb> Bombs = new List<Bomb>();
        List<Bomb> Booms = new List<Bomb>();

        System.Windows.Forms.Timer speedTimer = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer spawnTimer = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer helpTimer = new System.Windows.Forms.Timer();

        Random random = new Random();

        Image CarImage;
        Image BombImage;
        Image BoomImage;
        int moveX = 0;
        int moveY = 0;
        int speed = 10;

        Image surprisePack = Resource1.surprise;
        Rectangle packLocation;    
        int packX ;
        int packY ;
        int packSize = 100;
        bool help = false;
        

        int carX = 50;
        int carY = 50;
        int carSize = 100;
        Image currentCarImage;


        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            CarImage = Resource1.carRight;
            currentCarImage = CarImage;
            BombImage = Resource1.bomb;
            BoomImage = Resource1.boom;
            
            speedTimer.Interval = 30;
            speedTimer.Tick += (s, e) =>
            {
                foreach (var bomb in Bombs)
                {
                    bomb.X += bomb.dx;
                    bomb.Y += bomb.dy;

                    if (bomb.X <= 0 || bomb.X + bomb.Size >= this.ClientSize.Width)
                        bomb.dx = -bomb.dx;

                    if (bomb.Y <= 0 || bomb.Y + bomb.Size >= this.ClientSize.Height)
                        bomb.dy = -bomb.dy;
                }

                

                carX += moveX * speed;
                carY += moveY * speed;


                Rectangle carRect = new Rectangle(carX, carY, carSize, carSize);

                for (int i = Bombs.Count - 1; i >= 0; i--)
                {
                    if (Bombs[i].GetBounds().IntersectsWith(carRect))
                    {
                        
                        Booms.Add(new Bomb(BoomImage, Bombs[i].X, Bombs[i].Y, 0, 0));
                        Bombs.RemoveAt(i);

                        System.Windows.Forms.Timer boomTimer = new System.Windows.Forms.Timer();
                        boomTimer.Interval = 1500;
                        boomTimer.Tick += (s2, ev) =>
                        {
                            if (Booms.Count > 0)
                                Booms.RemoveAt(0);
                            boomTimer.Stop();
                        };
                        boomTimer.Start();
                    }
                }
                

                if(Bombs.Count > 25) 
                {
                    help = true;
                }

                this.MouseDown += (s, e) =>
                {

                    if (packLocation.Contains(e.Location))
                    {
                        help = false;
                        for (int i = 0; i < Bombs.Count; i++)
                        {
                            Bomb exploded = Bombs[i];
                            Booms.Add(new Bomb(BoomImage, exploded.X, exploded.Y, 0, 0));
                            Bombs.RemoveAt(i);                            
                        }
                        System.Windows.Forms.Timer boomTimer = new System.Windows.Forms.Timer();
                        boomTimer.Interval = 1500;
                        boomTimer.Tick += (s, ev) =>
                        {
                            Booms.Clear();
                            boomTimer.Stop();
                        };
                        boomTimer.Start();
                        
                    }

                };


                this.Invalidate();
            };
            speedTimer.Start();





            spawnTimer.Interval = 500;
            spawnTimer.Tick += (s, e) => SpawnBomb();
            spawnTimer.Start();

            this.KeyDown += (s, e) =>
            {

                if (e.KeyCode == Keys.Up)
                {
                    moveY = -1;
                    currentCarImage = Resource1.carUp;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    moveY = 1;
                    currentCarImage = Resource1.carDown;
                }
                else if (e.KeyCode == Keys.Left)
                {
                    moveX = -1;
                    currentCarImage = Resource1.carLeft;
                }
                else if (e.KeyCode == Keys.Right)
                {
                    moveX = 1;
                    currentCarImage = Resource1.carRight;
                }

            };

            this.KeyUp += (s, e) =>
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                    moveY = 0;

                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                    moveX = 0;
            };
        }

        private void SpawnBomb()
        {
         
            int side = random.Next(4);
            int x = 25;
            int y = 25;
            switch (side)
            {

                //deðerleri sol üst köþeye göre ayarladýk
                case 0://Sol
                    x = 10;
                    y = random.Next(10, this.Height - 150);
                    break;
                case 1://Sað
                    x = this.Width - 150;
                    y = random.Next(25, this.Height - 150);
                    break;
                case 2://Alt
                    x = random.Next(25, this.Width - 150);
                    y = this.Height - 150;
                    break;
                case 3://Üst
                    x = random.Next(10, this.Width - 150);
                    y = 10;
                    break;
            }

            int dx, dy;

            do
            {
                dx = random.Next(-5, 6);
                dy = random.Next(-5, 6);
            }
            while ((dx == 0 && dy == 0) || dx == 0 || dy == 0);

            Bombs.Add(new Bomb(BombImage, x, y, dx, dy));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (help)
            {
                packX = (this.ClientSize.Width / 2)-50;
                packY = (this.ClientSize.Height / 2)-50;
                e.Graphics.DrawImage(surprisePack, packX, packY, packSize, packSize);
                packLocation = new Rectangle(packX,packY,packSize,packSize);   
            }

            e.Graphics.DrawImage(currentCarImage, carX, carY, carSize, carSize);

            foreach (var bomb in Bombs)
            {
                e.Graphics.DrawImage(bomb.Image, bomb.X, bomb.Y, bomb.Size, bomb.Size);
            }

            foreach (var boom in Booms)
            {
                e.Graphics.DrawImage(boom.Image, boom.X, boom.Y, boom.Size, boom.Size);
            }


            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
