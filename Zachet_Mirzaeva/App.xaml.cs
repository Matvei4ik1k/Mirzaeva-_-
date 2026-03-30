using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Zachet_Mirzaeva.Models;

namespace Zachet_Mirzaeva
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static MirzaevaEntities context = new MirzaevaEntities();
    }
}
