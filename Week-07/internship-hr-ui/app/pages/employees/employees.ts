import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Employee } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employees.html',
  styleUrl: './employees.css'
})
export class Employees implements OnInit {
  private empService = inject(EmployeeService);

  employees: Employee[] = [];
  note = '';

  newEmp = {
    fullName: '',
    email: '',
    department: '',
    jobPosition: ''
  };

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.empService.getEmployees().subscribe((data) => {
      this.employees = data;
    });
  }

  addEmployee(): void {
    if (!this.newEmp.fullName.trim() || !this.newEmp.email.trim()) return;

    const payload = { ...this.newEmp };
    this.empService.addEmployee(payload).subscribe({
      next: (created) => {
        this.employees = [...this.employees, created];
        this.resetForm();
        this.note = 'Saved to API.';
      },
      error: () => {
        // Fallback when backend API is not running locally
        const nextId = this.employees.length ? Math.max(...this.employees.map(e => e.id)) + 1 : 1;
        this.employees = [...this.employees, { id: nextId, ...payload }];
        this.resetForm();
        this.note = 'Added locally (API offline).';
      }
    });
  }

  removeEmployee(id: number): void {
    this.empService.deleteEmployee(id).subscribe({
      next: () => {
        this.employees = this.employees.filter(e => e.id !== id);
      },
      error: () => {
        this.employees = this.employees.filter(e => e.id !== id);
        this.note = 'Removed locally (API offline).';
      }
    });
  }

  private resetForm(): void {
    this.newEmp = { fullName: '', email: '', department: '', jobPosition: '' };
  }
}
