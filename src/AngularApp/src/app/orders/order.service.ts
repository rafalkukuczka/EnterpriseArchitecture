import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CreateOrderRequest {
  items: Array<{
    productCode: string;
    quantity: number;
  }>;
}

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly api = '/api/orders';

  constructor(private readonly http: HttpClient) {}

  create(order: CreateOrderRequest): Observable<string> {
    return this.http.post<string>(this.api, order);
  }

  get(id: string): Observable<unknown> {
    return this.http.get<unknown>(`${this.api}/${id}`);
  }
}
