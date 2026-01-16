using CafeManagement.BLL;
using CafeManagement.Entities;
using System.Xml.Linq;

namespace CafeManagement.UI
{
    public partial class FrmDrink : Form
    {
        private DrinkBLL bll = new DrinkBLL();

        public FrmDrink()
        {
            InitializeComponent();
        }

        private async void FrmDrink_Load(object sender, EventArgs e)
        {
            dgvDrink.DataSource = await bll.GetAll();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            await bll.Add(new Drink
            {
                DrinkName = txtName.Text,
                Category = txtCategory.Text,
                Price = decimal.Parse(txtPrice.Text)
            });

            FrmDrink_Load(null, null);
        }
    }
}
