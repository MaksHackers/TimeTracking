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
using TimeTracking.Repositories;
using TimeTracking.Repositories.Implementations;

namespace TimeTracking.Forms
{
    public partial class FormPosition : Form
    {
        private readonly IPositionRepository _positionRepository;

        private int? _positionId;

        public int Id
        {
            set
            {
                try
                {
                    var position = _positionRepository.ReadPositionById(value);
                    if (position == null)
                    {
                        throw new InvalidDataException(nameof(position));
                    }

                    textBoxName.Text = position.Name;
                    textBoxDescription.Text = position.Description;
                    textBoxSalary.Text = position.Salary.ToString();
                    _positionId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormPosition(IPositionRepository positionRepository)
        {
            InitializeComponent();
            _positionRepository = positionRepository ?? 
                throw new ArgumentNullException(nameof(positionRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}
