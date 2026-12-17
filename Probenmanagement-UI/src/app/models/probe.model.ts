export interface Historie {
  alterStatus: string | null;
  neuerStatus: string | null;
  geaendertAm: string;
}

export interface Probe {
  probeId: number;
  brammennummer: string;
  probentyp: string;
  status: string;
  lagerplatz: string | null;
  erstelltAm: string;
  historien?: Historie[];
}

export interface ProbenResponse {
  data: Probe[];
  page: number;
  pageSize: number;
  total: number;
}

export interface ProbeCreate {
  brammennummer: string;
  material: string;
  probentyp: string;
  lagerplatzId: number | null;
  erstelltVon: number | null;
}
