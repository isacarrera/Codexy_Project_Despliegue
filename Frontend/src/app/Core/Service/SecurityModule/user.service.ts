import { Injectable } from '@angular/core';
import { GenericService } from '../generic.service';
import { UserMod, UserOptionsMod } from '../../Models/SecurityModule/UserMod.model';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserService extends GenericService<UserOptionsMod, UserMod> {

  constructor(http: HttpClient) {
    const urlBase = environment.apiURL + 'api/User/';
    super(http, urlBase);
  }

  getAllJWT(): Observable<UserMod[]>{
    return this.http.get<UserMod[]>(`${this.baseUrl}GetAllJWT/`);
  }
}
