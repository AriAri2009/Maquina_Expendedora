using Maquina.Models;

namespace Maquina
{
    public partial class MaquinaEx : Form
    {
        public MaquinaEx()
        {
            InitializeComponent();
        }
        ProductosMaquinaContext db = new ProductosMaquinaContext();
        decimal saldo_Usuario = 0;
        string cod_Elegido = "";
        string codSeleccionado = "";

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInventario();
            lbl_codigo.Visible = false;
            lbl_producto.Visible = false;
            lbl_precio.Visible = false;
            lbl_cantidad.Visible = false;
            lbl_process.Visible = false;
        }

        private void btn_dos_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "2";
        }

        private void btn_uno_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "1";
        }

        private void btn_tres_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "3";
        }

        private void btn_cuatro_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "4";
        }

        private void btn_cinco_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "5";

        }

        private void btn_seis_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "6";

        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "7";

        }

        private void btn_ocho_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "8";

        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "9";

        }

        private void btn_cero_Click(object sender, EventArgs e)
        {
            txt_dinero.Text = txt_dinero.Text + "0";

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            string valor = txt_dinero.Text;
            if (valor != "")
            {
                txt_dinero.Text = valor.Substring(0, valor.Length - 1);
            }
        }
        private void btn_pagar_Click(object sender, EventArgs e) //Es el botón ingresar
        {
            if (decimal.TryParse(txt_dinero.Text, out decimal monto))
            {
                saldo_Usuario += monto;
                lbl_Resultado.Text = $"Saldo disponible: {saldo_Usuario:C2}";
                lbl_mensajes.Text = "Saldo ingresado. Ahora digita el código del producto que desea!\n Luego precione el botón Enter!";
                txt_dinero.Clear();
            }

        }
        private void btn_enter_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(txt_dinero.Text))
            {
                lbl_Resultado.Text = "Por favor, ingresa el código del producto\n Al hacerlo precione el botón Enter.";
                return;
            }

            string busqueda = txt_dinero.Text;
            var prod = db.Productos.FirstOrDefault(p => p.Codigo == busqueda);

            if (prod != null)
            {
                cod_Elegido = prod.Codigo;


                MostrarImagen(prod.Codigo);



                if (saldo_Usuario >= Convert.ToDecimal(prod.Precio))
                {

                    if (prod.Cantidad > 0)
                    {
                        int cantidad = Convert.ToInt32(prod.Cantidad);
                        lbl_codigo.Visible = true;
                        lbl_producto.Visible = true;
                        lbl_precio.Visible = true;
                        lbl_cantidad.Visible = true;


                        lbl_producto.Text = $"Producto: {prod.Producto1}";
                        lbl_precio.Text = $"Precio: {prod.Precio:C2}";
                        lbl_cantidad.Text = $"Cantidad {cantidad}";
                        lbl_Resultado.Text = "¡Saldo suficiente! Despachando...";

                        pro_bar.Value = 0;
                        timer1.Start();

                        btn_enter.Enabled = false;
                        btn_ingresar.Enabled = false;
                    }
                    else
                    {
                        lbl_Resultado.Text = "Sin stock disponible.";
                        lbl_mensajes.Visible = false;
                    }
                }
                else
                {
                    int cantidad = Convert.ToInt32(prod.Cantidad);
                    lbl_producto.Visible = true;
                    lbl_precio.Visible = true;
                    lbl_cantidad.Visible = true;
                    lbl_mensajes.Visible = true;

                    lbl_producto.Text = $"Producto: {prod.Producto1}";
                    lbl_precio.Text = $"Precio: {prod.Precio:C2}";
                    lbl_cantidad.Text = $"Cantidad {cantidad}";
                    lbl_Resultado.Text = "Saldo Insuficiente, no se despacha el producto.....";
                    lbl_mensajes.Text = "Ingrese más dinero.";
                }
            }
            else
            {
                lbl_Resultado.Text = "Código inválido.";
                pic_producto.Image = null;
                lbl_producto.Visible = false;
                lbl_process.Visible = false;
                lbl_precio.Visible = false;
                lbl_mensajes.Visible = false;
                lbl_codigo.Visible = false;
                lbl_cantidad.Visible = false;

            }

            txt_dinero.Clear();
        }


        private void btn_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(codSeleccionado))
            {
                MessageBox.Show("Primero selecciona un producto de la tabla.");
                return;
            }

            using (var db = new Models.ProductosMaquinaContext())
            {
              
                var productoExistente = db.Productos.FirstOrDefault(p => p.Codigo == codSeleccionado);

                if (productoExistente != null)
                {
                    
                    if (int.TryParse(txt_cantidad.Text, out int nuevoStock))
                    {
                       
                        productoExistente.Cantidad = nuevoStock;

                        
                        db.Entry(productoExistente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                        db.SaveChanges();

                        RefrescarGrid();
                        MessageBox.Show("Stock actualizado con éxito.");

                        
                        dataGridView1.DataSource = db.Productos.ToList();

                        
                        codSeleccionado = "";
                        txt_cantidad.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Por favor, ingresa un número válido.");
                    }
                }
            }

        }
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            lbl_producto.Visible = true;
            lbl_process.Visible = true;
            lbl_precio.Visible = true;
            lbl_mensajes.Visible = true;
            lbl_codigo.Visible = true;
            lbl_cantidad.Visible = true;


            if (!string.IsNullOrEmpty(txt_dinero.Text))
            {
                lbl_mensajes.Text = "Operación cancelada. \nRecoja su dinero de la bandeja.";
            }
            else
            {
                lbl_Resultado.Text = "Sistema reiniciado. \nBienvenido.";
            }


            cod_Elegido = "";
            saldo_Usuario = 0;



            txt_dinero.Clear();
            lbl_producto.Text = "Producto: -";
            lbl_precio.Text = "Precio: -";
            lbl_cantidad.Text = "Stock: -";
            lbl_process.Text = "";
            lbl_mensajes.Text = "Ingrese el código del producto.";
            pro_bar.Value = 0;


            pic_producto.Image = null;


            btn_enter.Enabled = true;
            btn_ingresar.Enabled = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Cambia el "Codigo" por el número de columna si te sigue dando error
                    // Ejemplo: .Cells[0] si el código es la primera columna
                    codSeleccionado = dataGridView1.Rows[e.RowIndex].Cells["Codigo"].Value?.ToString() ?? "";

                    txt_cantidad.Text = dataGridView1.Rows[e.RowIndex].Cells["Cantidad"].Value?.ToString() ?? "0";

                    // Llenar los campos de texto
                    txt_codigo.Text = codSeleccionado;
                    txt_producto.Text = dataGridView1.Rows[e.RowIndex].Cells["Producto1"].Value?.ToString() ?? "";
                    txt_precio.Text = dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value?.ToString() ?? "";

                    // Bloqueos
                    txt_codigo.Enabled = false;
                    txt_producto.Enabled = false;
                    txt_precio.Enabled = false;
                    txt_cantidad.Enabled = true;
                    txt_cantidad.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar: Revisa si el nombre de la columna 'Codigo' es correcto.");
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pro_bar.Value < 100)
            {
                pro_bar.Value += 10;
            }
            else
            {
                timer1.Stop();

                var prod = db.Productos.FirstOrDefault(p => p.Codigo == cod_Elegido);

                if (prod != null)
                {
                  
                    prod.Cantidad -= 1;
                    saldo_Usuario -= (decimal)prod.Precio; 

                    db.SaveChanges(); 
                    RefrescarGrid(); 

                    lbl_Resultado.Text = $"¡Compra exitosa! Saldo restante: {saldo_Usuario:C2}";
                    lbl_mensajes.Text = "Gracias por su compra.";

                    cod_Elegido = "";
                }

                btn_enter.Enabled = true;
                btn_ingresar.Enabled = true;
            }
        }
        public void CargarInventario()
        {
            using (var db = new Models.ProductosMaquinaContext())
            {
                
                dataGridView1.DataSource = db.Productos.ToList();
            }
        }

        public void RefrescarGrid()
        {
            using (var db = new Models.ProductosMaquinaContext())
            {
                
                dataGridView1.DataSource = db.Productos.ToList();
            }
        }

        private void MostrarImagen(string code)
        {
            pic_producto.Image = null;
            switch (code)
            {
                case "1":
                    pic_producto.Image = Properties.Resources.Lays_Verdes;
                    break;
                case "2":
                    pic_producto.Image = Properties.Resources.Lays_de_queso;
                    break;
                case "3":
                    pic_producto.Image = Properties.Resources.Salami;
                    break;
                case "4":
                    pic_producto.Image = Properties.Resources.Cheetos;
                    break;
                case "5":
                    pic_producto.Image = Properties.Resources.Ruffles;
                    break;
                case "6":
                    pic_producto.Image = Properties.Resources.Fritos;
                    break;
                case "7":
                    pic_producto.Image = Properties.Resources.Coca_Cola;
                    break;
                case "8":
                    pic_producto.Image = Properties.Resources._7up;
                    break;
                case "9":
                    pic_producto.Image = Properties.Resources.Agua_cristal;
                    break;
                case "10":
                    pic_producto.Image = Properties.Resources.Jugo_de_naranja;
                    break;
                case "11":
                    pic_producto.Image = Properties.Resources.Jugo_de_Frut;
                    break;
                case "12":
                    pic_producto.Image = Properties.Resources.Fresa_yogurt;
                    break;

                default:
                    pic_producto.Image = null;
                    break;
            }
            pic_producto.SizeMode = PictureBoxSizeMode.Zoom;
        }

       
        


    }

}
