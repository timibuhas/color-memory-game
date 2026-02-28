using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Animation;
using System.Threading;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Joculet_de_memorie
{

    public partial class MainWindow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        List<int> ordinea = new List<int>();
        ObservableCollection<Button> elemente = new ObservableCollection<Button>();
        public int n = 4, nr = 0,delay=500,scor=0,highscor=0;
        //  public static readonly DependencyProperty Scorul = DependencyProperty.Register("ListLength", typeof(int), typeof(Window), new PropertyMetadata(null));

        Dictionary<int, Brush> culori = new Dictionary<int, Brush>()
        {
            {0,Brushes.Red },
            {1,Brushes.Blue },
            {2,Brushes.Yellow },
            {3,Brushes.Green }
        

        };
        public int Scor { get => scor; set { scor = value; NotifyPropertyChanged("Scor"); } }
        public int Highscor { get => highscor; set { highscor = value; NotifyPropertyChanged("Highscor"); } }

        public MainWindow()
        {
            InitializeComponent();
            Adaugare();
            cefama.ItemsSource = elemente;         
            MessageBox.Show("Jocul va incepe ! Puneti-va centurile !");
            Parcurgere();
        }
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));

            }

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            Button btn = (Button)sender;
                if (ordinea.ElementAt(nr) == (int)btn.Tag)
                {
                nr++;
                if (nr == ordinea.Count())
                {
                    Scor++;
                    if (Scor > Highscor)
                        Highscor = Scor;
                    Parcurgere();
                    nr = 0;
                }
                }
                else
                {
                MessageBox.Show("Ai pierdut ! Jocul va reincepe dupa semnalu sonor !");
                delay = 500;
                Scor = 0;
                nr = 0;
                ordinea.Clear();
                Parcurgere();
               
                }
        }
        void Adaugare()
        {
            for (int i = 0; i < n; i++)
            {
                Button btn = new Button();
                Random rnd = new Random();
                btn.Tag = i;
                btn.Background = culori.FirstOrDefault(x => x.Key == i).Value;
                btn.Click += Button_Click;
                btn.Style = FindResource("myButtonStyle") as Style;
                elemente.Add(btn);
            }
        }

        
        private async void Parcurgere()
        {
           elemente.ToList().ForEach(b => b.IsHitTestVisible = false);
            Random rnd = new Random();
            int a;
            a = rnd.Next(0, n);
            ordinea.Add(a);
            if (Scor%5==0)
            delay = delay - Scor*10;
            foreach (int i in ordinea)
            {
                await Task.Delay(delay);
                elemente.ElementAt(i).Background = Brushes.Black;
                await Task.Delay(delay);
                elemente.ElementAt(i).Background = culori.FirstOrDefault(x => x.Key == i).Value;
            }
            elemente.ToList().ForEach(b => b.IsHitTestVisible = true);
        }
    }
}