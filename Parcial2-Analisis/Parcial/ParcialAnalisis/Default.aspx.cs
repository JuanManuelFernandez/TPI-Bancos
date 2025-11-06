using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParcialAnalisis
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected float ConvertirValores(TextBox Txt)
        {
            float valor = 0;
            if(float.TryParse(Txt.Text, out valor))
            {
                return valor;
            }
            else
            {
                Response.Write("Ingresar solo numeros en los campos");
                return 0;
            }
        }
        protected void Btn_Cargar(object sender, EventArgs e)
        {
            float capital = 850000;
            //Nacion
            float valor1 = ConvertirValores(TxtNac1);
            float valor2 = ConvertirValores(TxtNac2);
            float valor3 = ConvertirValores(TxtNac3);
            //Provincia
            float valor4 = ConvertirValores(TxtProv1);
            float valor5 = ConvertirValores(TxtProv2);
            float valor6 = ConvertirValores(TxtProv3);
            //Hipotecario
            float valor7 = ConvertirValores(TxtHip1);
            float valor8 = ConvertirValores(TxtHip2);
            float valor9 = ConvertirValores(TxtHip3);

            //PROMEDIO NACION
            float Prom1 = (valor1 + valor2 + valor3) / 3;
            //PROMEDIO PROVINCIA
            float Prom2 = (valor4 + valor5 + valor6) / 3;
            //PROMEDIO HIPOTECARIO
            float Prom3 = (valor7 + valor8 + valor9) / 3;

            //ANUALES NACION
            float RendimientoNac = capital * (Prom1 / 100);
            float AnualFinal1 = capital + RendimientoNac;
            //ANUALES PROVINCIA
            float RendimientoProv = capital * (Prom2 / 100);
            float AnualFinal2 = capital + RendimientoProv;
            //ANUALES HIPOTECARIO
            float RendimientoHip = capital * (Prom3 / 100);
            float AnualFinal3 = capital + RendimientoHip;

            //TRIMESTRALES NACION
            float TasaTrimestralNac = Prom1 / 4;
            float TrimestralFinal1 = capital;
            for (int i = 0; i < 4; i++)
            {
                TrimestralFinal1 += TrimestralFinal1 * (TasaTrimestralNac / 100);
            }
            //TRIMESTRAL PROVINCIA
            float TasaTrimestalProv = Prom2 / 4;
            float TrimestralFinal2 = capital;
            for(int i = 0;i < 4;i++)
            {
                TrimestralFinal2 += TrimestralFinal2 * (TasaTrimestalProv / 100);
            }
            //TRIMESTRAL HIPOTECARIO
            float TasaTrimestralHip = Prom3 / 4;
            float TrimestralFinal3 = capital;
            for (int i = 0; i < 4; i++)
            {
                TrimestralFinal3 += TrimestralFinal3 * (TasaTrimestralHip / 100);
            }
            //MENSUAL NACION
            float TasaMensualNac = Prom1 / 12;
            float MensualFinal1 = capital;
            for (int i = 0; i < 12; i++)
            {
                MensualFinal1 += MensualFinal1 * (TasaMensualNac / 100);
            }
            //MENSUAL PROVINCIA
            float TasaMensualProv = Prom2 / 12;
            float MensualFinal2 = capital;
            for (int i = 0; i < 12; i++)
            {
                MensualFinal2 += MensualFinal2 * (TasaMensualProv / 100);
            }
            //MENSUAL HIPOTECARIO
            float TasaMensualHip = Prom3 / 12;
            float MensualFinal3 = capital;
            for (int i = 0; i < 12; i++)
            {
                MensualFinal3 += MensualFinal3 * (TasaMensualHip / 100);
            }

            float[] valores = new float[9];

            valores[0] = AnualFinal1;
            valores[1] = TrimestralFinal1;
            valores[2] = MensualFinal1;
            valores[3] = AnualFinal2;
            valores[4] = TrimestralFinal2;
            valores[5] = MensualFinal2;
            valores[6] = AnualFinal3;
            valores[7] = TrimestralFinal3;
            valores[8] = MensualFinal3;

            LblResultados.Visible = true;
            LblResultados.Text = $"Rendimientos obtenidos en cada modalidad para cada banco:<br/><br/>" +
                     $"<b>Modalidad 1: Anual</b><br/>" +
                     $"Banco Nación: ${AnualFinal1:N2}<br/>" +
                     $"Banco Provincia: ${AnualFinal2:N2}<br/>" +
                     $"Banco Hipotecario: ${AnualFinal3:N2}<br/><br/>" +
                     $"<b>Modalidad 2: Trimestral</b><br/>" +
                     $"Banco Nación: ${TrimestralFinal1:N2}<br/>" +
                     $"Banco Provincia: ${TrimestralFinal2:N2}<br/>" +
                     $"Banco Hipotecario: ${TrimestralFinal3:N2}<br/><br/>" +
                     $"<b>Modalidad 3: Mensual</b><br/>" +
                     $"Banco Nación: ${MensualFinal1:N2}<br/>" +
                     $"Banco Provincia: ${MensualFinal2:N2}<br/>" +
                     $"Banco Hipotecario: ${MensualFinal3:N2}<br/>";

            float maxValor = valores.Max();
            int indiceMax = Array.IndexOf(valores, maxValor);
            string bancoRecomendado = "";
            string opcionRentable = "";
            if (indiceMax >= 0 && indiceMax <= 2) // Índices 0-2: Provincia
            {
                bancoRecomendado = "Nacion";
                if (indiceMax == 0)
                {
                    opcionRentable = "Anual";
                }
                else if (indiceMax == 1)
                {
                    opcionRentable = "Trimestral";
                }
                else
                {
                    opcionRentable = "Mensual";
                }
            }
            else if (indiceMax >= 3 && indiceMax <= 5) // Índices 3-5: Nación
            {
                bancoRecomendado = "Provincia";
                if (indiceMax == 3)
                {
                    opcionRentable = "Anual";
                }
                else if (indiceMax == 4)
                {
                    opcionRentable = "Trimestral";
                }
                else
                {
                    opcionRentable = "Mensual";
                }
            }
            else if (indiceMax >= 6 && indiceMax <= 8) // Índices 6-8: Hipotecario
            {
                bancoRecomendado = "Hipotecario";
                if (indiceMax == 6)
                {
                    opcionRentable = "Anual";
                }
                else if (indiceMax == 7)
                {
                    opcionRentable = "Trimestral";
                }
                else
                {
                    opcionRentable = "Mensual";
                }
            }
            LblMasConveniente.Visible = true;
            LblMasConveniente.Text = $"La opción más rentable es: {opcionRentable} con un valor de ${maxValor:N2}. Banco recomendado: {bancoRecomendado}.";
        }

    }
}