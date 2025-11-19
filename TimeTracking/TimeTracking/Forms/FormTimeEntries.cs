using TimeTracking.Repositories;
using Unity;

namespace TimeTracking.Forms
{
    public partial class FormTimeEntries : Form
    {
        private readonly IUnityContainer _container;

        private readonly ITimeEntryRepository _timeEntryRepository;

        public FormTimeEntries(IUnityContainer container, ITimeEntryRepository timeEntryRepository)
        {
            InitializeComponent();
            _container = container ??
                throw new ArgumentNullException(nameof(container));
            _timeEntryRepository = timeEntryRepository ?? 
                throw new ArgumentNullException(nameof(timeEntryRepository));
        }

        private void FormTimeEntries_Load(object sender, EventArgs e)
        {
            try
            {
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormTimeEntry>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadList() => dataGridViewData.DataSource = _timeEntryRepository.ReadTimeEntries();
    }
}
