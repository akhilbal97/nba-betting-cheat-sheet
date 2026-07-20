import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { DatePipe } from '@angular/common';
import { GameToday } from '../../../models/game.models';

@Component({
  selector: 'app-game-card',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatChipsModule, DatePipe],
  templateUrl: './game-card.component.html',
  styleUrl: './game-card.component.scss',
})
export class GameCardComponent {
  readonly game = input.required<GameToday>();

  statusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'final':
        return 'status-final';
      case 'inprogress':
        return 'status-live';
      default:
        return 'status-scheduled';
    }
  }
}
