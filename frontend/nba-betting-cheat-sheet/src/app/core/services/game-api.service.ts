import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TodayGamesResponse } from '../../models/game.models';

@Injectable({ providedIn: 'root' })
export class GameApiService {
  private readonly http = inject(HttpClient);

  getTodayGames(): Observable<TodayGamesResponse> {
    return this.http.get<TodayGamesResponse>('/api/v1/games/today');
  }
}
