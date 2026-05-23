using appApiCafe;
using Newtonsoft.Json;//Librería para deserializar JSON
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;//librería para realizar solicitudes HTTP
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appApiCafe
{
    public partial class Form1 : Form
        
    {
        
        string descripcionOriginal = "";//variable para guardar la descripción originar
        string tituloOriginal = "";//variable que guarda ell titulo original
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        //evento clic del botón consultar
        private async void button1_Click(object sender, EventArgs e)
        {
            //llamada al método asíncrono
            await ConsultarCafe();
        }

        //método para consultar API
        private async Task ConsultarCafe()
        {
            string url =
       "https://api.sampleapis.com/coffee/hot";

            using (HttpClient cliente = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respuesta =
                        await cliente.GetAsync(url);

                    string json =
                        await respuesta.Content.ReadAsStringAsync();

                    if (respuesta.IsSuccessStatusCode)
                    {
                        //DESERIALIZAR JSON
                        List<Cafe> listaCafe =
                            JsonConvert.DeserializeObject<List<Cafe>>(json);

                        //GENERAR CAFÉ ALEATORIO
                        Random random = new Random();

                        int indice =
                            random.Next(listaCafe.Count);

                        Cafe cafe =
                            listaCafe[indice];

                        //MOSTRAR DATOS
                        lblTitulo.Text =
                            cafe.title;
                        tituloOriginal = cafe.title; 

                        txtDescripcion.Text =
                            cafe.description;

                        descripcionOriginal =
                            cafe.description;

                        //MOSTRAR INGREDIENTES
                        lblFecha.Text =
                            "Ingredientes: "
                            + string.Join(", ",
                            cafe.ingredients);

                        //CARGAR IMAGEN
                        picNasa.LoadAsync(cafe.image);
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se pudo obtener información");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error: " + ex.Message);
                }
            }
        }

        //método para traducir texto
        private async Task TraducirTexto()
        {
            //obtener el texto
            // TRADUCIR TÍTULO
            //TRADUCIR TÍTULO
            lblTitulo.Text =
                await Traducir(lblTitulo.Text);

            //TRADUCIR DESCRIPCIÓN
            txtDescripcion.Text =
                await Traducir(txtDescripcion.Text);
        }
        private async Task<string> Traducir(string texto)
        {
            //LIMPIAR TEXTO
            texto = texto.Replace("\n", " ")
                         .Replace("\r", " ")
                         .Replace("\"", "");

            //LIMITAR TEXTO
            if (texto.Length > 150)
            {
                texto = texto.Substring(0, 150);
            }

            string url =
                "https://api.mymemory.translated.net/get?q="
                + Uri.EscapeDataString(texto)
                + "&langpair=sv|es"; //traducir de sueco a español

            using (HttpClient cliente = new HttpClient())
            {
                try
                {
                    HttpResponseMessage respuesta =
                        await cliente.GetAsync(url);

                    string json =
                        await respuesta.Content.ReadAsStringAsync();

                    if (respuesta.IsSuccessStatusCode)
                    {
                        Traduccion datos =
                            JsonConvert.DeserializeObject<Traduccion>(json);

                        return datos.responseData.translatedText;
                    }
                }
                catch
                {

                }
            }

            return texto;
        }
        //botón traducir
        private async  void btnTraducir_Click(object sender, EventArgs e)
        {
            //llamada método de traducción
            await TraducirTexto();
        }

        //Botón para ver descripción original
        private void btnOriginal_Click(object sender, EventArgs e)
        {
            //mostrar texto original
            txtDescripcion.Text = descripcionOriginal;

            lblTitulo.Text =  tituloOriginal;
        }

        private void btnTraducir_MouseEnter(object sender, EventArgs e)
        {
            btnTraducir.BackColor = Color.SaddleBrown;
        }

        private void btnOriginal_MouseEnter(object sender, EventArgs e)
        {
            btnTraducir.BackColor = Color.SaddleBrown;
        }
    }
}
