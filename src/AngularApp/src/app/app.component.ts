import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';
import { OrderService } from './orders/order.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [JsonPipe],
  template: `
    <h1>Enterprise Architecture Demo</h1>
    <p>Angular + ASP.NET Core Web API + MSSQL + CQRS + RabbitMQ + Outbox</p>

    <button (click)="createOrder()">Create Order</button>

    <h2>Created order</h2>
    <pre>{{ order | json }}</pre>
  `
})
export class AppComponent {
  order: unknown;

  constructor(private readonly orders: OrderService) {}

  createOrder(): void {
    const payload = {
      items: [
        { productCode: 'PLC-001', quantity: 5 },
        { productCode: 'SCADA-002', quantity: 2 }
      ]
    };

    this.orders.create(payload).subscribe(id => {
      this.orders.get(id).subscribe(order => this.order = order);
    });
  }
}
