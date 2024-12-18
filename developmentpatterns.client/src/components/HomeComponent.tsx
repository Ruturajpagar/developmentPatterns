import { useEffect, useState } from 'react';
import { Button } from 'react-bootstrap';
import NamesApi from '../services/api/NamesApiService';
 
interface Name {
    id: number
    username: string;
}

function HomeComponent() {
    const [names, setNames] = useState<Name[]>();
    const [username, setUsername] = useState<string>("");

    useEffect(() => {
        namesList();
    }, []);

    const contents = names === undefined
        ? <p><em>Loading... Please refresh once the ASP.NET backend has started. See <a href="https://aka.ms/jspsintegrationreact">https://aka.ms/jspsintegrationreact</a> for more details.</em></p>
        : <div>
            <div className="mb-5">
                <input type="text"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)} />

                <Button variant="primary" onClick={async () => await addNewName()}>Add</Button>
            </div>
            <table className="table table-striped" aria-labelledby="tableLabel">
                <thead>
                    <tr>
                        <th>User Name</th>
                        <th>Action</th>
                    </tr>
                </thead>
                <tbody>
                    {names.map(name =>
                        <tr key={name.id}>
                            <td>{name.username}</td>
                            <td><Button variant="danger" onClick={async () => await deleteName(name.id)}>Delete</Button></td>
                        </tr>
                    )}
                </tbody>
            </table>;
            <div>Heeloo testing fetch</div>
            <div>Hello from test branch</div>
        </div>

    return (
        <div>
            <h1 id="tableLabel">Names List</h1>
            <p>This component demonstrates fetching data from the server.</p>
            {contents}
        </div>
    );

    async function namesList() {
        await NamesApi.getAllNames()
            .then((response) => {
                setNames(response.data);
            })
            .catch(() => {
                console.log("error getting all data");
            });
    }

    async function addNewName() {
        await NamesApi.addName(username)
            .then(() => {
                console.log("added successfully with 200");
                namesList();
            })
            .catch((error) => {
                console.log(error);
            });
    }

    async function deleteName(id: number) {
        await NamesApi.deleteNameById(id)
            .then(() => {
                console.log("deleted successfully");
                namesList();
            })
            .catch((error) => {
                console.log(error);
            });
    }
}

export default HomeComponent;
