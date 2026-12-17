export interface Statistik {
  gesamt: number;
  nachStatus: StatistikEintrag[];
  nachProbentyp: StatistikEintrag[];
  durchschnittlicheDurchlaufzeitMinuten: number;
}

export interface StatistikEintrag {
  name: string;
  anzahl: number;
}
