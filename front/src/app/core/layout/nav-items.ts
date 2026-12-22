import type { UserRole } from '@api';

export interface NavItem {
  /** Translation key for the item label. */
  label: string;
  /** Icon name registered with `provideIcons`. */
  icon: string;
  /** Route to navigate to. */
  path: string;
  /** Roles allowed to see this item; omit = visible to everyone. */
  roles?: UserRole[];
}

export const NAV_ITEMS: NavItem[] = [
  { label: 'layout.nav.frontDesk', icon: 'lucideLayoutDashboard', path: '/' },
  // { label: 'layout.nav.calendar', icon: 'lucideCalendarDays' },
  {
    label: 'layout.nav.patients',
    icon: 'lucideUsers',
    path: '/patients',
    roles: ['Assistant'],
  },
  // { label: 'layout.nav.documents', icon: 'lucideFolderSymlink', roles: ['doctor'] },
  // { label: 'layout.nav.reminders', icon: 'lucideBell' },
];
