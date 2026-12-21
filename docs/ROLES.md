# Roles & Features

> Target feature specification: what each role should be able to do in Revomed. Current implementation, endpoint paths and migration gaps are intentionally out of scope.
>
> **Authorization principle:** every permission is enforced by the backend. Hiding menu items or routes in the front end is UX only and never a security control.

## How to read this document

| Symbol | Meaning |
|---|---|
| ✅ | Allowed |
| 🟡 | Allowed with a scope restriction (own record, approval, audit, or a subset of fields) |
| ❌ | Not allowed |

## 1. Roles

| Role | Persona | Login methods | Data scope | Explicit non-goals |
|---|---|---|---|---|
| **Patient** | Person receiving care, portal account | Password + Google | Own record only | Any other patient, any staff function |
| **Medic** | Licensed clinician documenting encounters | Password | All patients clinically | Account, template and system administration |
| **Assistant** | Front desk / clerk / medical assistant | Password | All patients administratively; vitals | Clinical notes, report authoring/sign-off |
| **Admin** | Clinic / in-app system administrator | Password | In-app accounts, templates, audit, configuration | PHI by default, infrastructure operations |

### Semantics

- **Assistant** covers the front desk, patient registration, scheduling, triage capture, documents and release-of-information processing.
- **Medic** is the only clinical author. A future `Nurse` role may split triage, drafting and sign-off.
- **Admin has no routine PHI access.** Any clinical read is an explicit, time-boxed, audited break-glass action.
- **Google is Patient-only.** Staff accounts authenticate with a password (MFA required).
- **Email confirmation is account state, not a role.** Password activation requires confirmation before login; Google activation is confirmed by Google.

### Account provisioning

- **Staff accounts are centralized.** Admin creates/invites Medic, Assistant and Admin accounts and assigns the role. There is no staff self-signup and people never choose their own role.
- **Patient accounts are invitation-only.** An account exists only for a patient who already has a clinical record. The clinic creates the record and sends the invitation after the first visit, or after verifying an existing patient's identity. There is no public patient self-registration.
- **No record, no account.** A patient account is always linked to exactly one patient record; there is no unlinked portal account.
- **Every account has exactly one role.** The role is assigned when the account is created and changed only by Admin. Pending, invited, unconfirmed and suspended are account states, not roles.
- **Guests book without an account.** New patients and existing patients who are not logged in book as guests and manage the booking through the emailed link. The booking is linked to a patient record at check-in.
- **Access is reviewed.** Role changes, deactivations and offboarding take effect immediately; accounts are reviewed periodically.

## 2. Capability matrix

### Account & identity

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Activate a patient invitation | ✅ | ❌ | ❌ | ❌ |
| Accept a staff invitation | ❌ | ✅ | ✅ | ✅ |
| Google invitation activation / login | ✅ | ❌ | ❌ | ❌ |
| Confirm email after password activation | ✅ | ✅ | ✅ | ✅ |
| Password reset | ✅ | ✅ | ✅ | ✅ |
| View own profile | ✅ | ✅ | ✅ | ✅ |
| Edit own profile | 🟡 request | ✅ | ✅ | ✅ |
| Change password / enable MFA | ✅ | ✅ | ✅ | ✅ |

### Patient records

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Search / list patients | ❌ | ✅ | ✅ | ❌ |
| Create patient | ❌ | ✅ | ✅ | ❌ |
| Invite patient to the portal | ❌ | ❌ | ✅ | ❌ |
| View patient demographics | 🟡 own | ✅ | ✅ | ❌ |
| Edit patient demographics | 🟡 request | ❌ | ✅ | ❌ |
| Delete patient records | ❌ | ❌ | ❌ | ✅ audited |
| Export patient record (ROI) | ✅ own request | ❌ | ✅ process | ❌ |

### Clinical workflow

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Create visit | ❌ | ✅ | ❌ | ❌ |
| View visits | 🟡 own | ✅ | ❌ | ❌ |
| Amend / void visit | ❌ | ✅ audited | ❌ | ❌ |
| Record triage vitals | ❌ | ✅ | ✅ | ❌ |
| View triage / vitals | 🟡 own | ✅ | ✅ | ❌ |
| Read visit templates | ❌ | ✅ | ❌ | ✅ |
| Create / edit visit templates | ❌ | ❌ | ❌ | ✅ |
| Clinical suggestions search | ❌ | ✅ | ❌ | ❌ |
| View / download reports | 🟡 own | ✅ | ❌ | ❌ |
| Generate reports | ❌ | ✅ | ❌ | ❌ |
| Sign off / e-sign reports | ❌ | ✅ | ❌ | ❌ |

### Scheduling

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Book / reschedule / cancel own appointment | ✅ | 🟡 own | ✅ any | ❌ |
| Book for someone else | 🟡 authorized dependent or guest details | ❌ | ✅ any | ❌ |
| View own schedule | ✅ | ✅ | ✅ | ❌ |
| View full calendar | ❌ | 🟡 own / team | ✅ | ❌ |
| Manage slots and appointment status | ❌ | 🟡 own availability | ✅ | 🟡 config |
| Check in / mark completed / no-show | ❌ | ✅ own | ✅ | ❌ |

### Documents & privacy

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Upload documents | 🟡 own | ✅ | ✅ | ❌ |
| View / download documents | 🟡 own | ✅ | ✅ | ❌ |
| Manage own consent flags | ✅ | ❌ | ❌ | ❌ |
| View consent flags (to gate sharing) | 🟡 own | ✅ | ✅ | ❌ |
| Process release-of-information export | 🟡 request | ❌ | ✅ | ❌ |

### Administration & system

| Capability | Patient | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Create / invite / update / deactivate accounts | ❌ | ❌ | ❌ | ✅ |
| Assign roles | ❌ | ❌ | ❌ | ✅ audited |
| View immutable audit log | ❌ | ❌ | ❌ | ✅ |
| Configure notifications | ❌ | ❌ | ❌ | ✅ |
| View read-only service status (health, last backup timestamp) | ❌ | ❌ | ❌ | ✅ |
| Receive notifications / reminders | ✅ | ✅ | ✅ | ✅ |
| Secure messaging | ✅ | ✅ | 🟡 | ❌ |

## 3. Role details

### 3.1 Patient

**Goal:** a portal for the patient's own care, with limited self-service.

**Features**

- Activate a portal invitation (password or Google) sent by the clinic after the patient record exists.
- Confirm email after password activation; Google activation arrives confirmed.
- Access only the patient record linked to the account.
- View and request changes to own profile and contact details.
- View own visits, reports and triage/vitals; download and print.
- Book, reschedule and cancel own appointments; view available slots.
- Choose explicitly between **“for me”** and **“for someone else”** when booking:
  - **For me** uses the linked patient record.
  - **For someone else** either selects an authorized dependent or enters the other person's details as a guest booking. The appointment belongs to the person receiving care; the recipient (or guardian) receives the confirmation and manage link, while the payer receives only the receipt and never gains access to another adult's clinical record.
- Receive appointment and care reminders.
- Upload and view own documents (PDF/JPG/PNG).
- Manage own consent and privacy flags.
- Request a release-of-information export.
- Secure messaging and questionnaires (future).

**Forbidden**

- Patient directory, search, or any other patient's record.
- Booking under another adult's identity without their consent or an authorized relationship.
- Creating or editing visits, triage, templates, reports.
- Account administration or system configuration.

### 3.2 Medic

**Goal:** document encounters and produce the clinical output.

**Features**

- Search and view the patient directory; create patients.
- Create visits from templates and record clinical notes.
- Amend or void visits with an audit trail.
- Record triage vitals and view patient vitals.
- Read visit templates; search clinical suggestions.
- Generate, view, download and print medical and visit reports.
- Sign off / e-sign reports.
- Manage own availability and view own or team schedule.
- Check in, complete and mark no-show for own appointments.
- Upload and view clinical documents.
- View consent flags before sharing or exporting.
- Receive follow-up notifications.

**Forbidden**

- Account management or role assignment.
- Template authoring.
- Deleting patients.
- System configuration or audit administration.

### 3.3 Assistant

**Goal:** keep the front office running without exposing clinical content.

**Features**

- Search, register and edit patients.
- Invite a patient to the portal from their record.
- Link guest bookings to the correct patient record at check-in; create the record only when the patient is genuinely new.
- Record and view triage vitals.
- Manage the appointment calendar, slots, check-in and status changes.
- Upload and scan documents with metadata capture.
- Process release-of-information exports.
- View consent flags when preparing a release.
- Send patient reminders and front-desk notifications.

**Forbidden**

- Reading or authoring clinical notes / visits.
- Generating or signing reports.
- Templates, account administration, audit access.
- Deleting patients.

### 3.4 Admin

**Goal:** operate the in-app system and its accounts without routine access to clinical data or infrastructure controls.

**Features**

- Create, invite, update and deactivate staff accounts.
- Assign and change roles with an audit record.
- Force password reset and revoke access on offboarding.
- Create and manage visit templates, including versioning and publishing.
- View the immutable audit log.
- Configure notification templates and in-app delivery settings; provider credentials remain in infrastructure secrets.
- View a read-only service status page (overall health and last successful backup timestamp).
- Manage multi-site / tenant structure (future).
- Perform break-glass clinical access when explicitly granted; the action is time-boxed and audited.

**Forbidden**

- Routine reading of patient demographics, visits, triage, reports or documents.
- Clinical authoring of any kind.
- Break-glass access without an explicit, audited, time-boxed grant.
- Infrastructure controls: backups/restore, deployments, secrets, metrics and error tracking.
- Direct database access; that is a separate platform-operator responsibility with its own credentials and audit.

### 3.5 Anonymous

**Features**

- Activate a patient invitation with password or Google.
- Email verification and resend-confirmation.
- Login and password reset.
- Book and pay for a service as a guest, for themselves or for another person with that person's consent.
- Manage a guest booking through the emailed link (view, reschedule, cancel).
- Public legal and data-protection documents.

**Forbidden**

- Staff registration of any kind.
- Any access to patient records.

## 4. Cross-cutting features

| Feature | Requirement |
|---|---|
| Account provisioning | Staff accounts are created centrally by Admin; patient accounts are invitation-only and exist only after a clinical record exists; every account has exactly one role, and roles are never self-selected. |
| Guest booking | Guests can book and pay without an account and manage the booking through an emailed link; the booking is linked to a patient record at check-in, and booking never creates a clinical record. |
| Proxy booking | Logged-in patients explicitly choose “for me” or “for someone else”; the appointment belongs to the person receiving care, dependents require authorization, and the payer never gains access to another adult's record. |
| Authentication | Password and Google (Patient only); email confirmation for password activation; MFA for staff; lockout and password reset. |
| Access lifecycle | Immediate effect for role changes and deactivation; periodic access reviews; offboarding checklist. |
| Audit log | Immutable trail for authentication events, PHI access, exports, role changes and break-glass access. |
| RBAC tests | Automated coverage of every role/permission combination, including negative cases. |
| Search | Patients, visits, accounts and documents, filtered by role scope. |
| Notifications | Email/SMS reminders for appointments and care; configurable templates. |
| Document storage | Encrypted storage, access control, audit trail, inline viewer and virus scanning. |
| Release of information | Patient-initiated request, Assistant-processed bundle, audited. |
| Consent | Patient-managed flags; Medic and Assistant can view them to gate sharing. |
| E-sign | Report sign-off by Medic where the deployment supports it. |
| Accessibility | Keyboard navigation, semantic HTML, labels and screen-reader support. |
| Interoperability | FHIR-compatible Patient/Encounter/Observation API (future). |
| Multi-tenancy | Role and data partitioning per site or hospital group (future). |

## 5. Infrastructure & operations (outside the web app)

These responsibilities belong to the hosting/platform operator and engineering, not to the in-app Admin role. The clinic Admin cannot trigger them from the clinical application.

| Responsibility | Where it lives |
|---|---|
| Backups & restore | Automated, encrypted backups of the database and document storage run by the hosting platform; restore is performed only through an infrastructure runbook by a platform operator, followed by verification. |
| Deployments & CI/CD | Automated tests, linting, build and deployment run in the CI/CD pipeline with platform/engineering access. |
| Secrets | Database credentials, notification provider keys and signing keys live in a secret manager/environment, never in the clinical UI. |
| Monitoring, metrics & error tracking | Separate observability tooling (e.g. Sentry, metrics dashboard, uptime checks) with its own accounts; logs must not contain PHI. |
| Direct database access | Platform operator/DBA only, with separate credentials and audit; not available to clinic Admin. |
| Incident response & vulnerability management | Platform/engineering runbooks, alerting and patching. |
| In-app status (optional) | Admin may view a read-only status page showing service health and the last successful backup timestamp; no restore, delete, deploy or secret controls. |

The **platform/DevOps operator is not a fifth role in the clinical application.** If the same person also acts as clinic Admin, they use separate accounts and separate tools — separation of duties prevents a compromised clinic admin account from deleting backups or deploying code.
