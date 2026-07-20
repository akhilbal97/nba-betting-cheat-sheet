import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { GameApiService } from '../../core/services/game-api.service';
import { GameCardComponent } from '../../shared/components/game-card/game-card.component';
import { GameToday } from '../../models/game.models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    DatePipe,
    MatProgressSpinnerModule,
    MatButtonModule,
    MatIconModule,
    MatSnackBarModule,
    GameCardComponent,
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
})
export class HomeComponent implements OnInit {
  private readonly gameApi = inject(GameApiService);
  private readonly snackBar = inject(MatSnackBar);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly games = signal<GameToday[]>([]);
  readonly displayDate = signal<string>('');

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    this.loading.set(true);
    this.error.set(null);

    this.gameApi.getTodayGames().subscribe({
      next: (response) => {
        this.games.set(response.games);
        this.displayDate.set(response.date);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Unable to load today\'s games. Check that the API is running.');
        this.snackBar.open('Failed to load games', 'Retry', { duration: 5000 })
          .onAction()
          .subscribe(() => this.loadGames());
      },
    });
  }
}
