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


                }
        }
        }
        public FormEmployee()
        {
            InitializeComponent();
        } 
    }
}
