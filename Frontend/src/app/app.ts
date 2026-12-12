import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, signal,ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet,FormsModule,CommonModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App  implements OnInit{
  protected readonly title = signal('EmployeeInfo');
  isActive:boolean=true
  today: string = new Date().toISOString().split('T')[0];
  empObj: any = {
  empId: 0,
  empName: '',
  empEmail: '',
  passportId: 0,
  passportNo: '',
  expDate: ''
  
};
  
  empList =signal<any[]>([]);
  constructor(private http: HttpClient,private cd:ChangeDetectorRef){}
  onSave(){
    this.http.post("https://localhost:7150/api/employee",this.empObj).subscribe({
      next:(res:any)=>{
        debugger;
        alert("employee added successfully");
        this.isActive = false;
        this.getEmployees();
        this.clear();
      },
      error:(err:any)=>{
        debugger;
      }
    });
  }
  updateEmployee(id:number):void{
      this.http.put(`https://localhost:7150/api/employee/${id}`,this.empObj).subscribe({
        next:(res:any)=>{
          alert("employee updated successfully");
          this.isActive = false;
          this.getEmployees();
          this.clear();
          //this.cd.detectChanges();
        },
        error:(err:any)=>{}
      });
  }
  deleteEmployee(id:number):void{
        var confirmdata= confirm("Are you sure ? Do You really want to delete data? ");
        if(confirmdata){
        this.http.delete(`https://localhost:7150/api/employee/${id}`,this.empObj).subscribe({
        next:(res:any)=>{
          alert("employee deleted successfully");
          this.isActive = false;
          this.getEmployees();
          //this.cd.detectChanges();
        },
        error:(err:any)=>{}
      });
    }
  }
  findEmployee(id:number){
    this.http.get(`https://localhost:7150/api/employee/${id}`).subscribe({
      next:(res:any)=>{
        this.empObj.empId= res.empId;
        this.empObj.passportId=res.passportId;
         this.empObj.empName= res.empName;
         this.empObj.empEmail=res.empEmail;
         this.empObj.passportNo=res.passportNo;
         this.empObj.expDate=res.expDate;

         this.isActive = false;
         this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger;
      }
    });
          
  }
  clear():void{
         this.empObj.empName='';
         this.empObj.empEmail='';
         this.empObj.passportNo='';
         this.empObj.expDate='';
  }
  getEmployees():void{
    this.http.get("https://localhost:7150/api/employee").subscribe({
      next:(res:any)=>{
        debugger;
        this.empList.set(res);
        this.isActive = true;
        this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger; 
      }
     });
  }
  ngOnInit():void{
     this.http.get("https://localhost:7150/api/employee").subscribe({
      next:(res:any)=>{
        debugger;
        this.empList.set(res);
        this.cd.detectChanges();
      },
      error:(err:any)=>{
        debugger; 
      }
     });
  }
}
