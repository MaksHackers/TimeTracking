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
using TimeTracking.Repositories.Implementations;

namespace TimeTracking.Forms
{
    public partial class FormProject : Form
    {
        private readonly IProjectRepository _projectRepository;

        private int? _projectId;

        public int Id
        {
            set
            {
                try
                {
                    var project = _projectRepository.ReadProjectById(value);
                    if (project == null)
                    {
                        throw new InvalidDataException(nameof(project));
                    }

                    textBoxName.Text = project.Name;
                    dateTimePickerStartDate.Value = project.StartDate;
                    comboBoxProjectType.SelectedItem = project.Type;
                    _projectId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        public FormProject(IProjectRepository projectRepository)
        {
            InitializeComponent();
            _projectRepository = projectRepository ??
                throw new ArgumentNullException(nameof(projectRepository));
            comboBoxProjectType.DataSource = Enum.GetValues(typeof(ProjectType));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxName.Text)
                || comboBoxProjectType.SelectedIndex < 1)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (_projectId.HasValue)
            {
                _projectRepository.UpdateProject(CreateProject(_projectId.Value));
            }
            else
            {
                _projectRepository.CreateProject(CreateProject(_projectId.Value));
            }

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Project CreateProject(int id) =>
                Project.CreateEntity(id, textBoxName.Text, dateTimePickerStartDate.Value, (ProjectType)comboBoxProjectType.SelectedItem!);
    }
}
