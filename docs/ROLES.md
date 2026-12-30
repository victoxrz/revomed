# Roles & Features

> Current feature specification: what each role can do in Revomed with the capabilities implemented today. Planned capabilities are listed at the end.
>
> **Authorization principle:** every permission is enforced by the backend. Hiding menu items or routes in the front end is UX only and never a security control.

## How to read this document

| Symbol | Meaning |
|---|---|
| ✅ | Allowed |
| 🟡 | Allowed with a scope restriction |
| ❌ | Not allowed |

## 1. Roles

| Role | Persona | Login methods | Data scope | Explicit non-goals |
|---|---|---|---|---|
| **Client** | Patient, guardian, or authorized dependent using the portal | Password + Google | Linked patient records only (visits and reports) | Patient directory, any unlinked patient, any staff function |
| **Medic** | Licensed clinician documenting encounters | Password | All patients clinically | Client/account management, template administration |
| **Assistant** | Front desk / clerk / medical assistant | Password | All patients administratively; client accounts and links; vitals | Clinical notes, visits, reports |
| **Admin** | Clinic / in-app system administrator | Password | Staff accounts and templates | Routine patient access, client/link management |

### Semantics

- **Client** is the role assigned to every non-staff account (patients, guardians, and authorized dependents). A client account can only access patient records linked to it through an active `PatientLink`, and only through the endpoints that allow the Client role (visits and reports).
- **Client accounts** are linked many-to-many to patient records: one patient record can be linked to several accounts, and one account can be linked to several patient records (for example, a guardian managing several dependents).
- Each link carries a relationship — `Self` or `Parent` — and is revoked by setting an end date; revoked links are kept in the database as history.
- A patient record can have at most one active `Self` link, and an account can be the `Self` of at most one patient record. Staff accounts are never linked to patient records. Suspended accounts cannot be linked.
- **Google is Client-only.** Staff accounts authenticate with a password only.
- Account states are `Created`, `Invited`, `Active` and `Suspended`. They are states, not roles.
- **Assistant** handles patient registration/edit, triage capture, and client account management (invite clients and manage their patient links).
- **Medic** is the only clinical author: creates visits and reads templates/suggestions, and can create/list/view patients and record/view triage.
- **Admin** manages staff accounts and visit templates, and can call the patient delete placeholder. Admin has no endpoint access to patient records, client accounts, links, visits, triage, reports or suggestions.

### Account provisioning

- **Staff accounts are managed by Admin.** Admin creates staff accounts (`Medic`, `Assistant`, `Admin`), lists/views them, invites them (only `Created`/`Invited` accounts can be invited), and suspends/reactivates them. There is no self-signup and people do not choose their own role.
- **Client accounts are managed by Assistant.** Assistant invites non-staff accounts by email, gets the portal acceptance link to share, lists/views clients, and links/revokes patient records.
- Client invitation creates a `Created` account or re-invites an existing `Created`/`Invited` client account, then moves it to `Invited`. Staff accounts cannot be invited as clients; active clients are rejected as already active; suspended clients are rejected as suspended. Invitation tokens are only valid while the account is `Invited`.
- No email delivery exists yet: the app returns the acceptance link for Assistant to share.
- An invitation can be accepted with a password (staff and clients) or with Google (clients only). Accepting sets the account `Active` and email-confirmed.
- **Activation does not require linked records.** A client account can be active with no linked patient records, and links may be created or revoked before or after activation.
- **Patient records are separate from accounts.** Assistant can create a patient record without creating any account. Account and patient identity are joined only through `PatientLink`.

## 2. Capability matrix

### Account & identity

| Capability | Client | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Log in with email + password | ✅ | ✅ | ✅ | ✅ |
| Log in with Google (Client role only) | ✅ | ❌ | ❌ | ❌ |
| Activate an invitation with password | ✅ | ✅ | ✅ | ✅ |
| Activate a client invitation / log in with Google | ✅ | ❌ | ❌ | ❌ |
| View invitation info (email + available methods) | anonymous | anonymous | anonymous | anonymous |
| Log out | ✅ | ✅ | ✅ | ✅ |
| View own session/account claims (`/accounts/me`) | ✅ | ✅ | ✅ | ✅ |
| View own staff profile (`/accounts/profile`) | ❌ | ✅ | ✅ | ✅ |

### Clients & patient links

| Capability | Client | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| List / view client accounts | ❌ | ❌ | ✅ | ❌ |
| Invite a client (create `Created` account or re-invite `Created`/`Invited`; returns acceptance link) | ❌ | ❌ | ✅ | ❌ |
| Link a patient record to a client account | ❌ | ❌ | ✅ | ❌ |
| List a patient's links (`includeEnded` query flag available) | ❌ | ❌ | ✅ | ❌ |
| Revoke a client's link to a patient record (sets end date) | ❌ | ❌ | ✅ | ❌ |

### Patient records

| Capability | Client | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| List patients (paged) | ❌ | ✅ | ✅ | ❌ |
| View patient demographics | ❌ | ✅ | ✅ | ❌ |
| Create patient | ❌ | ✅ | ✅ | ❌ |
| Edit patient demographics | ❌ | ❌ | ✅ | ❌ |
| Delete patient record (currently a placeholder endpoint; no deletion is performed) | ❌ | ❌ | ❌ | ✅ |

### Clinical workflow

| Capability | Client | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| Create visit | ❌ | ✅ | ❌ | ❌ |
| View visits by patient (includes embedded triage data when present) | 🟡 active link | ✅ | ❌ | ❌ |
| Record triage vitals | ❌ | ✅ | ✅ | ❌ |
| View latest triage vitals | ❌ | ✅ | ✅ | ❌ |
| Read visit templates | ❌ | ✅ | ❌ | ✅ |
| Create / edit visit templates | ❌ | ❌ | ❌ | ✅ |
| Clinical suggestions search | ❌ | ✅ | ❌ | ❌ |
| Download / print medical report | 🟡 active link | ✅ | ❌ | ❌ |
| Download / print visit report | 🟡 active link | ✅ | ❌ | ❌ |

### Staff accounts

| Capability | Client | Medic | Assistant | Admin |
| --- | :---: | :---: | :---: | :---: |
| List / view staff accounts | ❌ | ❌ | ❌ | ✅ |
| Create staff account (`Medic`, `Assistant`, `Admin`) | ❌ | ❌ | ❌ | ✅ |
| Invite staff account (returns acceptance link) | ❌ | ❌ | ❌ | ✅ |
| Suspend / reactivate staff account | ❌ | ❌ | ❌ | ✅ |

## 3. Role details

### 3.1 Client

**Goal:** a portal for patients and their guardians or authorized dependents, with limited self-service.

**Current features**

- Log in with password or Google (Google login is Client-only).
- Activate an invitation with password or Google using the link sent by the clinic.
- View own account session claims (id, email, phone, role).
- View visits for patient records with an active link to the account, including embedded triage data and medic/template data returned by the visit endpoint.
- Download and print medical and visit reports for patient records with an active link (`MedicalReport`, `VisitReport` resolve access through the active `PatientLink`).
- Access is limited to records linked through active `PatientLink`s. Removed/ended links have no effect.

**Forbidden / not available to Client**

- Client account management, patient list, patient detail/edit endpoints, triage endpoints, template endpoints, suggestions, and staff account endpoints.
- Staff profile endpoint (`/accounts/profile`) explicitly rejects the Client role; use `/accounts/me` for session info.
- Patient directory, direct creation/editing of visits, triage, templates or reports.

### 3.2 Medic

**Goal:** document encounters and produce clinical output.

**Current features**

- Log in, accept staff invitation, view own staff profile.
- List and view patients; create patients.
- Create visits from templates and record clinical notes.
- View visits by patient.
- Record triage vitals and view latest triage vitals.
- Read visit templates and search clinical suggestions.
- Download/print medical and visit reports for any patient.

**Forbidden / not available to Medic**

- Editing or deleting patients, client account management, and patient links.
- Client list/view/invite.
- Templates authoring.
- Staff account administration.

### 3.3 Assistant

**Goal:** keep the front office running without exposing clinical content.

**Current features**

- Log in, accept staff invitation, view own staff profile.
- List, view, create and edit patients (delete is Admin only and currently a placeholder).
- List/view clients (non-staff accounts) and invite clients by email; receive the acceptance link.
- Link patient records to client accounts with a relationship (`Self` or `Parent`), list a patient's links, and revoke links by setting an end date.
- Record triage vitals and view latest triage vitals.

**Forbidden / not available to Assistant**

- Viewing or authoring visits and reports.
- Clinical suggestions and templates.
- Staff account administration and deleting patients.
- Client link restrictions: staff accounts, suspended accounts, duplicate active links, and duplicate active `Self` links are rejected.

### 3.4 Admin

**Goal:** operate in-app staff accounts and visit templates without routine access to clinical data.

**Current features**

- Log in, accept staff invitation, view own staff profile.
- List/view staff accounts, create staff accounts (`Medic`, `Assistant`, `Admin`), invite staff (returns acceptance link), suspend and reactivate staff accounts.
- List/get/create/update visit templates.
- Call the patient delete endpoint (currently a no-op placeholder that returns OK).

**Forbidden / not available to Admin**

- Routine reading of patients, visits, triage, reports, client accounts or patient links.
- Clinical authoring of any kind.
- Role changes and staff profile updates are not implemented yet.
- Infrastructure controls (backups, deployments, secrets, metrics) are outside the web app.

### 3.5 Anonymous

**Current features**

- Log in with email/password, log in with Google (Client accounts only).
- Inspect invitation info (email and accepted methods) and accept invitations with password or Google (Google only for client accounts).
- Log out.
- No public registration or staff signup.

## 4. Cross-cutting notes

| Feature | Current behavior |
|---|---|
| Account provisioning | Staff accounts: Admin creates/invites/lists/views/suspends/reactivates. Client accounts: Assistant invites by email, re-invites pending/invited accounts, and can link patient records before or after activation. No automated email delivery; endpoints return acceptance links. |
| Patient links | Created/revoked by Assistant. Active links are required for Client access to visits and reports. At most one active `Self` link per patient record and per account; staff/suspended accounts cannot be linked; unique active `(PatientId, AccountId)` pair is enforced by the database. |
| Patient portal data | Client role can access only visit listing and medical/visit report downloads, gated by an active `PatientLink`. |
| Authentication | Password and Google (Client only); invited accounts become active on accept; login requires active status; lockout after 5 failed attempts for 15 minutes; invitation tokens are Identity tokens under the `Invitation` purpose. |
| Validation | Endpoints validate request shapes with FluentValidation; persistence constraints (unique IDNP, link pairs, foreign keys) are enforced in PostgreSQL and surfaced as errors. |

## 5. Planned / not implemented yet

These are target capabilities from the product roadmap; there are currently no endpoints or enforcement for them:

- Password reset, change password, MFA for staff, editing own profile, role changes and staff account updates.
- Scheduling and appointments (booking, reschedule, cancel, slots, calendar, check-in, statuses, guest booking, proxy booking).
- Documents (upload/view/download, metadata, virus scanning), consent flags, release-of-information export, secure messaging, notifications/reminders.
- Client self-profile editing/request flows, patient search, visit amend/void, report sign-off/e-sign, audit log, break-glass access, multi-tenancy, FHIR interoperability.
- Additional roles (for example `Nurse`).
