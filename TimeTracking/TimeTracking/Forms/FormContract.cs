using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimeTracking.Entities;
using TimeTracking.Entities.Enums;
using TimeTracking.Repositories;

namespace TimeTracking.Forms
{
    public partial class FormContract : Form
    {
        private readonly IContractRepository _contractRepository;

        public FormContract(IContractRepository contractRepository,
            IProjectRepository projectRepository,
            IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _contractRepository = contractRepository ??
                throw new ArgumentNullException(nameof(contractRepository));

            comboBoxProject.DataSource = projectRepository.ReadProjects();
            comboBoxProject.DisplayMember = "Name";
            comboBoxProject.ValueMember = "Id";

            ColumnEmployee.DataSource = employeeRepository.ReadEmployees();
            ColumnEmployee.DisplayMember = "FullName";
            ColumnEmployee.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewEmployees.RowCount < 1 ||
                    comboBoxProject.SelectedIndex < 0 ||
                    string.IsNullOrEmpty(textBoxClient.Text) ||
                    string.IsNullOrEmpty(textBoxBudget.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                _contractRepository.CreateContract(Contract.CreateOperation(0,
                    textBoxClient.Text, (int)comboBoxProject.SelectedValue!, CreateListContractEmployeesFromDataGrid(), decimal.Parse(textBoxBudget.Text)));

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private List<ContractEmployee> CreateListContractEmployeesFromDataGrid()
        {
            var list = new List<ContractEmployee>();
            foreach (DataGridViewRow row in dataGridViewEmployees.Rows)
            {
                if (row.Cells["ColumnEmployee"].Value == null ||
                    row.Cells["ColumnProjectPosition"].Value == null)
                {
                    continue;
                }

                list.Add(ContractEmployee.CreateElement(0, Convert.ToInt32(row.Cells["ColumnEmployee"].Value),
                    Convert.ToString(row.Cells["Column"].Value)!));
            }

            return list;
        }
    }
}
