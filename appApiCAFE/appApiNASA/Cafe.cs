using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace appApiCafe
    {
        //CLASE PARA DESERIALIZAR DATOS DEL CAFÉ
        public class Cafe
        {
            //NOMBRE DEL CAFÉ
            public string title { get; set; }

            //DESCRIPCIÓN
            public string description { get; set; }

            //LISTA DE INGREDIENTES
            public List<string> ingredients { get; set; }

            //URL DE LA IMAGEN
            public string image { get; set; }
        }
 }

