import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
@Injectable({
  providedIn: 'root',
})

export class AuthService {
  private baseUrl:string="http://localhost:5047/api/Auth";
  private userPayLoad:any;
  constructor(private http:HttpClient,private router:Router){
    this.userPayLoad=this.decodeToken();
  }
  signUp(userObj:any){
    return this.http.post<any>(`${this.baseUrl}/register`, userObj);
  }
  login(loginObj:any){
    return this.http.post<any>(`${this.baseUrl}/login`, loginObj);
  }
  logout(){
    localStorage.clear();
    this.router.navigate(['login']);
  }
  storeToken(tokenValue: string) {
    localStorage.setItem('token', tokenValue);
  }
  getToken() {
    return localStorage.getItem('token');
  }
  isLoggendIn():boolean{
    const token=this.getToken();
    if(!token){
      return false;
    }
    try{
      const decoded: any = jwtDecode(token);
      const isTokenExpired = decoded.exp * 1000 < Date.now();
      if (isTokenExpired) {
        this.logout(); 
        return false;
      }
      return true;
    }catch(e){
      return false;
    }
  }
  decodeToken() {
    const token = this.getToken();
    if (token) {
      return jwtDecode(token);
    }
    return null;
  }
  getFullNameFromToken() {
    if (this.userPayLoad)
      return this.userPayLoad.unique_name;
  }
  getRoleFromToken() {
    if (this.userPayLoad)
      return this.userPayLoad.role;
  }

}
