import { Routes } from '@angular/router';

import { Dashboard } from './pages/dashboard/dashboard.component';
import { ProbenOverview } from './pages/proben-overview/proben-overview.component';
import { ProbeCreate } from './pages/probe-create/probe-create.component';
import { ProbeDetail } from './pages/probe-detail/probe-detail.component';
import { Statistik } from './pages/statistik/statistik.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    path: 'dashboard',
    component: Dashboard
  },
  {
    path: 'proben',
    component: ProbenOverview
  },
  {
    path: 'probe-neu',
    component: ProbeCreate
  },
  {
    path: 'probe/:id',
    component: ProbeDetail
  },
  {
    path: 'statistik',
    component: Statistik
  }
];
