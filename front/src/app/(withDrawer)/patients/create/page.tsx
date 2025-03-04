"use client";
import { create } from "./actions";
import { useActionState } from "react";

export default function Page() {
  const [state, action] = useActionState(create, undefined);
  const fieldErrors = state?.errors?.fieldErrors || {};

  return (
    <div className="flex justify-center items-center">
      <form action={action} className="w-96">
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Nume</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="last_name"
              type="text"
              className="grow w-full"
              placeholder="Nume"
              required
            />
          </div>
          {fieldErrors.last_name && (
            <div className="text-sm">{fieldErrors.last_name}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Prenume</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="first_name"
              type="text"
              className="grow"
              placeholder="Prenume"
              required
            />
          </div>
          {fieldErrors.first_name && (
            <div className="text-sm">{fieldErrors.first_name}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Data nasterii</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input name="birthday" type="date" required />
          </div>
          {fieldErrors.birthday && (
            <div className="text-sm">{fieldErrors.birthday}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Gen</span>
          </div>
          <select className="select-bordered flex mb-4" name="gender" required>
            <option value="Male">Male</option>
            <option value="Female">Female</option>
            <option value="Other">Other</option>
          </select>
          {fieldErrors.gender && (
            <div className="text-sm">{fieldErrors.gender}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Grupa sangvina</span>
          </div>
          <select
            className="select-bordered flex mb-4"
            name="bloodType"
            required
          >
            <option value="A+">A+</option>
            <option value="A-">A-</option>
            <option value="B+">B+</option>
            <option value="B-">B-</option>
            <option value="AB+">AB+</option>
            <option value="AB-">AB-</option>
            <option value="O+">O+</option>
            <option value="O-">O-</option>
          </select>
          {fieldErrors.bloodType && (
            <div className="text-sm">{fieldErrors.bloodType}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">IDNP</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="idnp"
              type="text"
              className="grow"
              placeholder="IDNP"
              required
            />
          </div>
          {fieldErrors.idnp && (
            <div className="text-sm">{fieldErrors.idnp}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Numar de telefon</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="phone"
              type="text"
              className="grow"
              placeholder="Numar de telefon"
              required
            />
          </div>
          {fieldErrors.phone && (
            <div className="text-sm">{fieldErrors.phone}</div>
          )}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Job</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="job"
              type="text"
              className="grow"
              placeholder="Job"
              required
            />
          </div>
          {fieldErrors.job && <div className="text-sm">{fieldErrors.job}</div>}
        </label>
        <label className="form-control mb-4">
          <div className="label">
            <span className="label-text">Adresa</span>
          </div>
          <div className="input input-bordered flex mb-4 w-full">
            <input
              name="address"
              type="text"
              className="grow"
              placeholder="Adresa"
              required
            />
          </div>
          {fieldErrors.address && (
            <div className="text-sm">{fieldErrors.address}</div>
          )}
        </label>
        <button className="btn btn-neutral block" type="submit">
          Salvare
        </button>
      </form>
    </div>
  );
}
