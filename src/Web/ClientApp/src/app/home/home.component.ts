import { Component } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../environments/environment';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
})
export class HomeComponent {
  user = '';
  text = '';
  messages: { senderId?: string; content?: string; sentAt?: string }[] = [];
  private hub?: signalR.HubConnection;

  async ngOnInit(): Promise<void> {
    this.hub = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl)
      .withAutomaticReconnect()
      .build();

    this.hub.on('ReceiveMessage', payload => {
      this.messages = [...this.messages, payload];
    });

    await this.hub.start();
  }

  async send(): Promise<void> {
    if (!this.user || !this.text || !this.hub) return;
    await this.hub.invoke('SendMessage', this.user, this.text);
    this.text = '';
  }
}
