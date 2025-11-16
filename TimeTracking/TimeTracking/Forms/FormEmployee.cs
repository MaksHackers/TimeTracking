using TimeTracking.Entities;
using TimeTracking.Repositories;
using TimeTracking.Repositories.Implementations;

namespace TimeTracking.Forms
{
    public partial class FormEmployee : Form
    {
        private readonly IEmployeeRepository _employeeRepository;

        private int? _employeeId;

        public int Id
        {
            set
            {
                try
                {
                    var employee = _employeeRepository.ReadEmployeeById(value);
                    if (employee == null)
                    {
                        throw new InvalidDataException(nameof(employee));
                    }

                    textBoxFullName.Text = employee.FullName;
                    dateTimePickerHireDate.Value = employee.HireDate;
                    textBoxEmail.Text = employee.Email;
                    comboBoxPosition.SelectedIndex = employee.PositionId;
                    _employeeId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        public FormEmployee(IEmployeeRepository employeeRepository,IPositionRepository positionRepository)
        {
            InitializeComponent();
            _employeeRepository = employeeRepository ??
                throw new ArgumentNullException(nameof(EmployeeRepository));

            comboBoxPosition.DataSource = positionRepository.ReadPositions();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFullName.Text) 
                    || string.IsNullOrWhiteSpace(textBoxEmail.Text) 
                    || comboBoxPosition.SelectedIndex < 1)
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_employeeId.HasValue)
                {
                    _employeeRepository.UpdateEmployee(CreateEmployee(_employeeId.Value));
                } 
                else
                {
                    _employeeRepository.CreateEmployee(CreateEmployee(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Employee CreateEmployee(int id) => Employee.CreateEntity(id,
            textBoxFullName.Text,
            comboBoxPosition.SelectedIndex,
            dateTimePickerHireDate.Value,
            textBoxEmail.Text);
    }
}
