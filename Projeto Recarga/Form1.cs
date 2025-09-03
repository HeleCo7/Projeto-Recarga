using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Recarga
{
    public partial class Frm_Recarga : Form
    {
        public Frm_Recarga()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        { 
            BackColor = Color.DarkViolet;//Formatação da cor de fundo
            Lbl_BemVindo.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Nome.ForeColor = Color.White;//formatação da fonte branca
            Lbl_DDD.ForeColor = Color.White;//formatação da fonte branca
            Lbl_ValorRecarga.ForeColor = Color.White;//formatação da fonte branca
            Lbl_SelecioneoValor.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Operadores.ForeColor = Color.White;//formatação da fonte branca
            Lbl_OperadoraSele.ForeColor = Color.White;//formatação da fonte branca
            Lbl_NumerodoCelular.ForeColor = Color.White;//formatação da fonte branca
            Rad_Claro.ForeColor = Color.White;//formatação da fonte branca
            Rad_Oi.ForeColor = Color.White;//formatação da fonte branca
            Rad_Vivo.ForeColor = Color.White;//formatação da fonte branca
            Rad_Tim.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V1.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V2.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V3.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V4.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V5.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V6.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V7.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V8.ForeColor = Color.White;//formatação da fonte branca

            Lbl_BemVindo.Enabled = true; // ativando as teclas
            Lbl_Nome.Enabled = true;// ativando as teclas
            Lbl_DDD.Enabled = true;// ativando as teclas
            Lbl_ValorRecarga.Enabled = true;// ativando as teclas
            Lbl_SelecioneoValor.Enabled = true;// ativando as teclas
            Lbl_Operadores.Enabled = true;// ativando as teclas
            Lbl_OperadoraSele.Enabled = true;// ativando as teclas
            Lbl_NumerodoCelular.Enabled = true;// ativando as teclas
            Rad_Claro.Enabled = true;// ativando as teclas
            Rad_Oi.Enabled = true;// ativando as teclas
            Rad_Vivo.Enabled = true;// ativando as teclas
            Rad_Tim.Enabled = true;// ativando as teclas
            Lbl_V1.Enabled = true;// ativando as teclas
            Lbl_V2.Enabled = true;// ativando as teclas
            Lbl_V3.Enabled = true;// ativando as teclas
            Lbl_V4.Enabled = true;// ativando as teclas
            Lbl_V5.Enabled = true;// ativando as teclas
            Lbl_V6.Enabled = true;// ativando as teclas
            Lbl_V7.Enabled = true;// ativando as teclas
            Lbl_V8.Enabled = true;// ativando as teclas
            Lbl_DadoRecarga.Enabled = true;// ativando as teclas
            Btn_Enviar.Enabled = true;// ativando as teclas
            Txt_DDD.Enabled = true;// ativando as teclas
            Txt_Nome.Enabled = true;// ativando as teclas
            Txt_NumeroCelular.Enabled = true; // ativando as teclas  
            Txt_OperadoraSele.Enabled = false;// ativando as teclas
            Txt_ValorRecarga.Enabled = false;// ativando as teclas
            Btn_1.Enabled = true;// ativando as teclas
            Btn_2.Enabled = true;// ativando as teclas
            Btn_3.Enabled = true;// ativando as teclas
            Btn_4.Enabled = true;// ativando as teclas
            Btn_8.Enabled = true;// ativando as teclas
            Btn_6.Enabled = true;// ativando as teclas
            Btn_7.Enabled = true;// ativando as teclas
            Btn_5.Enabled = true;// ativando as teclas

            Btn_1.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_1.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_2.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_2.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_3.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_3.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_4.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_4.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_8.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_8.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_6.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_6.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_7.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_7.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_5.ForeColor = Color.Violet; // mudando a cor da borda
            Btn_5.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 


            //Atribuição
            Txt_OperadoraSele.Text = Rad_Vivo.Text; // incluindo a operadora no textBox (Atribuição)

            //Valores e Validade da Recarga
            Btn_1.Text = "12 reais"; //valor do botão
            Lbl_V1.Text = "30 dias";//label da validade

            Btn_2.Text = "15 reais";//valor do botão
            Lbl_V2.Text = "30 dias";//label da validade

            Btn_3.Text = "20 reais";//valor do botão
            Lbl_V3.Text = "30 dias";//label da validade

            Btn_4.Text = "30 reais";//valor do botão
            Lbl_V4.Text = "30 dias";//label da validade

            Btn_5.Text = "35 reais";//valor do botão
            Lbl_V5.Text = "90 dias";//label da validade

            Btn_6.Text = "40 reais";//valor do botão
            Lbl_V6.Text = "90 dias";//label da validade

            Btn_7.Text = "100 reais";//valor do botão
            Lbl_V7.Text = "180 dias";//label da validade

            Btn_8.Text = "200 reais";//valor do botão
            Lbl_V8.Text = "365 dias";//label da validade


            //Colocar uma Gif
            Pic_Image.Image = Properties.Resources.vivo; // colocar imagem no projeto

            Txt_ValorRecarga.Clear();//Limpar o valor apos mudar de operadora 

            Txt_Nome.Focus(); // colocar o cursor no Nome





           

        }

        private void Rad_Caro_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Red;//Formatação da cor de fundo

            Lbl_BemVindo.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Nome.ForeColor = Color.White;//formatação da fonte branca
            Lbl_DDD.ForeColor = Color.White;//formatação da fonte branca
            Lbl_ValorRecarga.ForeColor = Color.White;//formatação da fonte branca
            Lbl_SelecioneoValor.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Operadores.ForeColor = Color.White;//formatação da fonte branca
            Lbl_OperadoraSele.ForeColor = Color.White;//formatação da fonte branca
            Lbl_NumerodoCelular.ForeColor = Color.White;//formatação da fonte branca
            Rad_Claro.ForeColor = Color.White;//formatação da fonte branca
            Rad_Oi.ForeColor = Color.White;//formatação da fonte branca
            Rad_Vivo.ForeColor = Color.White;//formatação da fonte branca
            Rad_Tim.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V1.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V2.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V3.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V4.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V5.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V6.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V7.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V8.ForeColor = Color.White;//formatação da fonte branca

            Lbl_BemVindo.Enabled = true; // ativando as teclas
            Lbl_Nome.Enabled = true;// ativando as teclas
            Lbl_DDD.Enabled = true;// ativando as teclas
            Lbl_ValorRecarga.Enabled = true;// ativando as teclas
            Lbl_SelecioneoValor.Enabled = true;// ativando as teclas
            Lbl_Operadores.Enabled = true;// ativando as teclas
            Lbl_OperadoraSele.Enabled = true;// ativando as teclas
            Lbl_NumerodoCelular.Enabled = true;// ativando as teclas
            Rad_Claro.Enabled = true;// ativando as teclas
            Rad_Oi.Enabled = true;// ativando as teclas
            Rad_Vivo.Enabled = true;// ativando as teclas
            Rad_Tim.Enabled = true;// ativando as teclas
            Lbl_V1.Enabled = true;// ativando as teclas
            Lbl_V2.Enabled = true;// ativando as teclas
            Lbl_V3.Enabled = true;// ativando as teclas
            Lbl_V4.Enabled = true;// ativando as teclas
            Lbl_V5.Enabled = true;// ativando as teclas
            Lbl_V6.Enabled = true;// ativando as teclas
            Lbl_V7.Enabled = true;// ativando as teclas
            Lbl_V8.Enabled = true;// ativando as teclas
            Lbl_DadoRecarga.Enabled = true;// ativando as teclas
            Btn_Enviar.Enabled = true;// ativando as teclas
            Txt_DDD.Enabled = true;// ativando as teclas
            Txt_Nome.Enabled = true;// ativando as teclas
            Txt_NumeroCelular.Enabled = true; // ativando as teclas  
            Txt_OperadoraSele.Enabled= false;// ativando as teclas
            Txt_ValorRecarga.Enabled = false;// ativando as teclas
            Btn_1.Enabled = true;// ativando as teclas
            Btn_2.Enabled = true;// ativando as teclas
            Btn_3.Enabled = true;// ativando as teclas
            Btn_4.Enabled = true;// ativando as teclas
            Btn_8.Enabled = true;// ativando as teclas
            Btn_6.Enabled = true;// ativando as teclas
            Btn_7.Enabled = true;// ativando as teclas
            Btn_5.Enabled = true;// ativando as teclas

            Btn_1.ForeColor = Color.Black; // mudando a cor da borda
            Btn_1.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_2.ForeColor = Color.Black; // mudando a cor da borda
            Btn_2.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_3.ForeColor = Color.Black; // mudando a cor da borda
            Btn_3.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_4.ForeColor = Color.Black; // mudando a cor da borda
            Btn_4.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_8.ForeColor = Color.Black; // mudando a cor da borda
            Btn_8.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_6.ForeColor = Color.Black; // mudando a cor da borda
            Btn_6.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_7.ForeColor = Color.Black; // mudando a cor da borda
            Btn_7.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_5.ForeColor = Color.Black; // mudando a cor da borda
            Btn_5.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_Enviar.ForeColor = Color.Black;

            // Atribuição
            Txt_OperadoraSele.Text = Rad_Claro.Text; // Incluindo a operadora no textBox( Atribuição)

            //Valores e Validade da Recarga
            Btn_1.Text = "12 reais";//valor do botão
            Lbl_V1.Text = "30 dias";//label da validade

            Btn_2.Text = "15 reais";//valor do botão
            Lbl_V2.Text = "30 dias";//label da validade

            Btn_3.Text = "20 reais";//valor do botão
            Lbl_V3.Text = "60 dias";//label da validade

            Btn_4.Text = "25 reais";//valor do botão
            Lbl_V4.Text = "60 dias";//label da validade

            Btn_5.Text = "30 reais";//valor do botão
            Lbl_V5.Text = "90 dias";//label da validade

            Btn_6.Text = "35 reais";//valor do botão
            Lbl_V6.Text = "90 dias";//label da validade

            Btn_7.Text = "50 reais";//valor do botão
            Lbl_V7.Text = "120 dias";//label da validade

            Btn_8.Text = "100 reais";//valor do botão
            Lbl_V8.Text = "180 dias";//label da validade

            //Colocar um Gif
            Pic_Image.Image = Properties.Resources.claro1; // Colocando imagem pelo resource

            Txt_ValorRecarga.Clear();//Limpar o valor apos mudar de operadora 

            Txt_Nome.Focus(); // colocar o cursor no Nome
        } 

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Blue;//Formatação da cor de fundo


            Lbl_BemVindo.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Nome.ForeColor = Color.White;//formatação da fonte branca
            Lbl_DDD.ForeColor = Color.White;//formatação da fonte branca
            Lbl_ValorRecarga.ForeColor = Color.White;//formatação da fonte branca
            Lbl_SelecioneoValor.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Operadores.ForeColor = Color.White;//formatação da fonte branca
            Lbl_OperadoraSele.ForeColor = Color.White;//formatação da fonte branca
            Lbl_NumerodoCelular.ForeColor = Color.White;//formatação da fonte branca
            Rad_Claro.ForeColor = Color.White;//formatação da fonte branca
            Rad_Oi.ForeColor = Color.White;//formatação da fonte branca
            Rad_Vivo.ForeColor = Color.White;//formatação da fonte branca
            Rad_Tim.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V1.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V2.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V3.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V4.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V5.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V6.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V7.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V8.ForeColor = Color.White;//formatação da fonte branca

            Lbl_BemVindo.Enabled = true; // ativando as teclas
            Lbl_Nome.Enabled = true;// ativando as teclas
            Lbl_DDD.Enabled = true;// ativando as teclas
            Lbl_ValorRecarga.Enabled = true;// ativando as teclas
            Lbl_SelecioneoValor.Enabled = true;// ativando as teclas
            Lbl_Operadores.Enabled = true;// ativando as teclas
            Lbl_OperadoraSele.Enabled = true;// ativando as teclas
            Lbl_NumerodoCelular.Enabled = true;// ativando as teclas
            Rad_Claro.Enabled = true;// ativando as teclas
            Rad_Oi.Enabled = true;// ativando as teclas
            Rad_Vivo.Enabled = true;// ativando as teclas
            Rad_Tim.Enabled = true;// ativando as teclas
            Lbl_V1.Enabled = true;// ativando as teclas
            Lbl_V2.Enabled = true;// ativando as teclas
            Lbl_V3.Enabled = true;// ativando as teclas
            Lbl_V4.Enabled = true;// ativando as teclas
            Lbl_V5.Enabled = true;// ativando as teclas
            Lbl_V6.Enabled = true;// ativando as teclas
            Lbl_V7.Enabled = true;// ativando as teclas
            Lbl_V8.Enabled = true;// ativando as teclas
            Lbl_DadoRecarga.Enabled = true;// ativando as teclas
            Btn_Enviar.Enabled = true;// ativando as teclas
            Txt_DDD.Enabled = true;// ativando as teclas
            Txt_Nome.Enabled = true;// ativando as teclas
            Txt_NumeroCelular.Enabled = true; // ativando as teclas  
            Txt_OperadoraSele.Enabled = false;// ativando as teclas
            Txt_ValorRecarga.Enabled = false;// ativando as teclas
            Btn_1.Enabled = true;// ativando as teclas
            Btn_2.Enabled = true;// ativando as teclas
            Btn_3.Enabled = true;// ativando as teclas
            Btn_4.Enabled = true;// ativando as teclas
            Btn_8.Enabled = true;// ativando as teclas
            Btn_6.Enabled = true;// ativando as teclas
            Btn_7.Enabled = true;// ativando as teclas
            Btn_5.Enabled = true;// ativando as teclas

            Btn_1.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_1.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_2.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_2.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_3.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_3.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_4.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_4.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_8.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_8.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_6.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_6.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_7.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_7.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_5.ForeColor = Color.RoyalBlue; // mudando a cor da borda
            Btn_5.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_Enviar.ForeColor = Color.Black;

            //Atribuição
            Txt_OperadoraSele.Text = Rad_Tim.Text;// incluindo a operadora no textBox (Atribuição)

            //Valores e Validade da Recarga
            Btn_1.Text = "10 reais";//valor do botão
            Lbl_V1.Text = "30 dias";//label da validade

            Btn_2.Text = "15 reais";//valor do botão
            Lbl_V2.Text = "30 dias";//label da validade

            Btn_3.Text = "20 reais";//valor do botão
            Lbl_V3.Text = "30 dias";//label da validade

            Btn_4.Text = "30 reais";//valor do botão
            Lbl_V4.Text = "90 dias";//label da validade

            Btn_5.Text = "40 reais";//valor do botão
            Lbl_V5.Text = "90 dias";//label da validade

            Btn_6.Text = "50 reais";//valor do botão
            Lbl_V6.Text = "180 dias";//label da validade

            Btn_7.Text = "60 reais"; //valor do botão
            Lbl_V7.Text = "180 dias"; //label da validade

            Btn_8.Text = "100 reais"; //valor do botão
            Lbl_V8.Text = "180 dias";//label da validade

            //Colocar uma Gif
            Pic_Image.Image = Properties.Resources.tim;

            Txt_ValorRecarga.Clear();//Limpar o valor apos mudar de operadora 

            Txt_Nome.Focus(); // colocar o cursor no Nome
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Orange;//Formatação da cor de fundo

            Lbl_BemVindo.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Nome.ForeColor = Color.White;//formatação da fonte branca
            Lbl_DDD.ForeColor = Color.White;//formatação da fonte branca
            Lbl_ValorRecarga.ForeColor = Color.White;//formatação da fonte branca
            Lbl_SelecioneoValor.ForeColor = Color.White;//formatação da fonte branca
            Lbl_Operadores.ForeColor = Color.White;//formatação da fonte branca
            Lbl_OperadoraSele.ForeColor = Color.White;//formatação da fonte branca
            Lbl_NumerodoCelular.ForeColor = Color.White;//formatação da fonte branca
            Rad_Claro.ForeColor = Color.White;//formatação da fonte branca
            Rad_Oi.ForeColor = Color.White;//formatação da fonte branca
            Rad_Vivo.ForeColor = Color.White;//formatação da fonte branca
            Rad_Tim.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V1.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V2.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V3.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V4.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V5.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V6.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V7.ForeColor = Color.White;//formatação da fonte branca
            Lbl_V8.ForeColor = Color.White;//formatação da fonte branca

            Lbl_BemVindo.Enabled = true; // ativando as teclas
            Lbl_Nome.Enabled = true;// ativando as teclas
            Lbl_DDD.Enabled = true;// ativando as teclas
            Lbl_ValorRecarga.Enabled = true;// ativando as teclas
            Lbl_SelecioneoValor.Enabled = true;// ativando as teclas
            Lbl_Operadores.Enabled = true;// ativando as teclas
            Lbl_OperadoraSele.Enabled = true;// ativando as teclas
            Lbl_NumerodoCelular.Enabled = true;// ativando as teclas
            Rad_Claro.Enabled = true;// ativando as teclas
            Rad_Oi.Enabled = true;// ativando as teclas
            Rad_Vivo.Enabled = true;// ativando as teclas
            Rad_Tim.Enabled = true;// ativando as teclas
            Lbl_V1.Enabled = true;// ativando as teclas
            Lbl_V2.Enabled = true;// ativando as teclas
            Lbl_V3.Enabled = true;// ativando as teclas
            Lbl_V4.Enabled = true;// ativando as teclas
            Lbl_V5.Enabled = true;// ativando as teclas
            Lbl_V6.Enabled = true;// ativando as teclas
            Lbl_V7.Enabled = true;// ativando as teclas
            Lbl_V8.Enabled = true;// ativando as teclas
            Lbl_DadoRecarga.Enabled = true;// ativando as teclas
            Btn_Enviar.Enabled = true;// ativando as teclas
            Txt_DDD.Enabled = true;// ativando as teclas
            Txt_Nome.Enabled = true;// ativando as teclas
            Txt_NumeroCelular.Enabled = true; // ativando as teclas  
            Txt_OperadoraSele.Enabled = false;// ativando as teclas
            Txt_ValorRecarga.Enabled = false;// ativando as teclas
            Btn_1.Enabled = true;// ativando as teclas
            Btn_2.Enabled = true;// ativando as teclas
            Btn_3.Enabled = true;// ativando as teclas
            Btn_4.Enabled = true;// ativando as teclas
            Btn_8.Enabled = true;// ativando as teclas
            Btn_6.Enabled = true;// ativando as teclas
            Btn_7.Enabled = true;// ativando as teclas
            Btn_5.Enabled = true;// ativando as teclas

            Btn_1.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_1.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_2.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_2.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_3.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_3.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_4.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_4.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_8.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_8.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_6.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_6.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_7.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_7.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão 
            Btn_5.ForeColor = Color.Gold; // mudando a cor da borda
            Btn_5.FlatAppearance.MouseOverBackColor = Color.White; // mudando a cor do botão
            Btn_Enviar.ForeColor = Color.Black;

            //Atribuição
            Txt_OperadoraSele.Text = Rad_Oi.Text;// incluindo a operadora no textBox (Atribuição)

            //Valores e Validade da Recarga
            Btn_1.Text = "10 reais";//valor do botão
            Lbl_V1.Text = "30 dias";//label da vaidade

            Btn_2.Text = "15 reais";//valor do botão
            Lbl_V2.Text = "30 dias";// label da vaidade

            Btn_3.Text = "20 reais";//valor do botão
            Lbl_V3.Text = "45 dias";// label da vaidade

            Btn_4.Text = "25 reais";//valor do botão
            Lbl_V4.Text = "45 dias";// label da vaidade

            Btn_5.Text = "30 reais";//valor do botão
            Lbl_V5.Text = "90 dias";// label da vaidade

            Btn_6.Text = "35 reais"; //valor do botão
            Lbl_V6.Text = "90 dias";// label da vaidade

            Btn_7.Text = "40 reais";//valor do botão 
            Lbl_V7.Text = "90 dias"; // label da vaidade

            Btn_8.Text = "50 reais"; //valor do botão
            Lbl_V8.Text = "90 dias";// label da vaidade

            //Colocar uma Gif
            Pic_Image.Image = Properties.Resources.oi;

            Txt_ValorRecarga.Clear();//Limpar o valor apos mudar de operadora 

            Txt_Nome.Focus(); // colocar o cursor no Nome

        }
         
        private void Btn_1_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_1.Text; //Atribuição incluindo o valor do botão no text   
        }
        private void Btn_2_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_2.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_3_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_3.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_4_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_4.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_5_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_5.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_6_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_6.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_7_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_7.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_8_Click(object sender, EventArgs e)
        {
            Txt_ValorRecarga.Text = Btn_8.Text;//Atribuição incluindo o valor do botão no text
        }

        private void Btn_Enviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show ("Sua solicitação foi realizada com sucesso", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
