using System;
using TipCalculator.Models;

namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {
        private CuentaConsumo cuenta;

        public MainPage()
        {
            InitializeComponent();
            cuenta = new CuentaConsumo(0, 0);
            this.BindingContext = cuenta;
            //LimpiarInformación();
        }
        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            cuenta.Calcular();
        }


        private void LimpiarInformación(object sender, EventArgs e)
        {
            cuenta.Limpiar();
        }
    }
}
