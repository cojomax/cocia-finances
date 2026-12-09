import "./App.css";
import { useListInstitutions } from "@/api/generated/institutions/institutions.ts";

function App() {
  const { data: institutions, isPending, isError } = useListInstitutions();

  if (isPending) return <p>Loading institutions…</p>;
  if (isError) return <p>Couldn't load institutions.</p>;

  return (
    <ul>
      {institutions.map((institution) => (
        <li key={institution.id}>
          {institution.name} ({institution.country})
        </li>
      ))}
    </ul>
  );
}

export default App;
