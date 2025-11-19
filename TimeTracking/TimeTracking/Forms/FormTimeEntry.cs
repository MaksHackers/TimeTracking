using TimeTracking.Entities;
using TimeTracking.Entities.Enums;
using TimeTracking.Repositories;

namespace TimeTracking.Forms
{
    public partial class FormTimeEntry : Form
    {
        private readonly ITimeEntryRepository _timeEntryRepository;

        public FormTimeEntry(ITimeEntryRepository timeEntryRepository,
            IEmployeeRepository employeeRepository,
            IContractRepository contractRepository)
        {
            InitializeComponent();
            _timeEntryRepository = timeEntryRepository ??
                throw new ArgumentNullException(nameof(timeEntryRepository));

            comboBoxEmployee.DataSource = employeeRepository.ReadEmployees();
            comboBoxEmployee.DisplayMember = "FullName";
            comboBoxEmployee.ValueMember = "Id";

            comboBoxContract.DataSource = contractRepository.ReadContracts();
            comboBoxContract.DisplayMember = "Id";
            comboBoxContract.ValueMember = "Id";

            foreach (var elem in Enum.GetValues(typeof(ActivityType)))
            {
                checkedListBoxActivity.Items.Add(elem);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxEmployee.SelectedIndex < 0 ||
                    comboBoxContract.SelectedIndex < 0 ||
                    string.IsNullOrEmpty(textBoxHours.Text) ||
                    checkedListBoxActivity.CheckedItems.Count == 0)
                {
                    throw new Exception("Имеются незаполненные поля");
                }
                ActivityType activityType = ActivityType.None;
                foreach (var elem in checkedListBoxActivity.CheckedItems)
                {
                    activityType |= (ActivityType)elem;
                }

                _timeEntryRepository.CreateTimeEntry(TimeEntry.CreateOperation(0, 
                    (int)comboBoxEmployee.SelectedValue!, 
                    (int)comboBoxContract.SelectedValue!, 
                    decimal.Parse(textBoxHours.Text), activityType));

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}
