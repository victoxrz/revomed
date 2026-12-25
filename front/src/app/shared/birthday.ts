export function parseBirthday(value: string) {
  const date = new Date(`${value.slice(0, 10)}T00:00:00`); // local midnight
  if (Number.isNaN(date.getTime())) return null;

  const today = new Date();
  const hadBirthday =
    today.getMonth() > date.getMonth() ||
    (today.getMonth() === date.getMonth() && today.getDate() >= date.getDate());
  const age = today.getFullYear() - date.getFullYear() - (hadBirthday ? 0 : 1);

  return { date, age: Math.max(0, age) };
}
