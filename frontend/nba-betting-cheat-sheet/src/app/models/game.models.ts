export interface TeamSummary {
  id: string;
  name: string;
  abbreviation: string;
  city: string;
}

export interface GameToday {
  id: string;
  awayTeam: TeamSummary;
  homeTeam: TeamSummary;
  scheduledAt: string;
  status: string;
  homeScore?: number;
  awayScore?: number;
}

export interface TodayGamesResponse {
  date: string;
  timeZone: string;
  games: GameToday[];
}
