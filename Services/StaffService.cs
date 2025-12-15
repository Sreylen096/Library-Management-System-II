using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProjectLibrary.Services
{
    public class StaffService
    {
        private readonly StaffRepository _staffRepository = new StaffRepository();

        public List<Staff> GetAllStaff()
        {
            return _staffRepository.GetAllStaff();
        }

        public Staff GetStaffById(int staffId)
        {
            return _staffRepository.GetStaffById(staffId);
        }

        public bool AddStaff(Staff staff, byte[] photo = null)
        {
            if (!ValidateStaff(staff))
            {
                return false;
            }

            return _staffRepository.AddStaff(staff, photo);
        }

        public bool UpdateStaff(Staff staff, byte[] photo = null)
        {
            if (!ValidateStaff(staff))
            {
                return false;
            }

            return _staffRepository.UpdateStaff(staff, photo);
        }

        public bool DeleteStaff(int staffId)
        {
            return _staffRepository.DeleteStaff(staffId);
        }

        // Staff validation method
        private bool ValidateStaff(Staff staff)
        {
            //if (string.IsNullOrWhiteSpace(staff.StaffName) || staff.StaffName.Length < 3)
            //{
            //    MessageBox.Show("Staff name must be at least 3 characters.");
            //    return false;
            //}

            if (string.IsNullOrWhiteSpace(staff.StaffPosition))
            {
                MessageBox.Show("Staff position is required.");
                return false;
            }

            if (staff.Salary < 0)
            {
                MessageBox.Show("Salary must be a positive value.");
                return false;
            }

            if (staff.HiredDate > DateTime.Now)
            {
                MessageBox.Show("Hired date cannot be in the future.");
                return false;
            }

            return true;
        }
        public (int TotalCount, int FemaleCount, int MaleCount) GetStaffCounts()
        {
            return _staffRepository.GetStaffCounts();
        }
    }
}
