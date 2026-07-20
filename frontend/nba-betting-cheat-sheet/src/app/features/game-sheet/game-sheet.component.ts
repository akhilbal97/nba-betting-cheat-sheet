import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-game-sheet',
  standalone: true,
  imports: [RouterLink, MatButtonModule, MatIconModule],
  templateUrl: './game-sheet.component.html',
  styleUrl: './game-sheet.component.scss',
})
export class GameSheetComponent {
  private readonly route = inject(ActivatedRoute);
  readonly gameId = this.route.snapshot.paramMap.get('id');
}
