import axios from 'axios';

const NamesApi = {
    getAllNames: async () => {
        return await axios.get('names');
    },

    addName: async (username:string) => {
        return await axios.post('names', username, {
            headers: {
                'Content-Type': 'application/json'
            }
        })
    },

    deleteNameById: async (id:number) => {
        return await axios.delete(`names/${id}`);
    }
};

export default NamesApi;