import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, catchError } from 'rxjs';
import { Employee } from '../models/employee';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private http = inject(HttpClient);
  // Adjust port if EmployeeManagement.API runs on another port
  private apiUrl = 'http://127.0.0.1:5000/api/employees';

  private fallbackEmployees: Employee[] = [
    {
      id: 1,
      fullName: 'Abdalrhman Alzokimi',
      email: 'abdalrhman@hr.local',
      department: 'Engineering',
      jobPosition: 'Full Stack Intern'
    }
  ];

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(this.apiUrl).pipe(
      catchError(() => of(this.fallbackEmployees))
    );
  }

  addEmployee(emp: Omit<Employee, 'id'>): Observable<Employee> {
    return this.http.post<Employee>(this.apiUrl, emp);
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
