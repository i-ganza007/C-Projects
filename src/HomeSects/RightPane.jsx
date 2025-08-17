import Create from '../assets/Create.png'
import Trash from '../assets/Trash.png'
import { supabase } from '../../utils/supabase';
function RightPane({selectedNote,setSelectedNote}) {
  // const [selId,setselId] = useState('')
  // console.log(selectedNote)
  // // useEffect(()=>{
  // //   setselId(`${selectedNote.id}`)
  // //   console.log(selId)

  // // },[])
async function handleChange(e) {
  const updatedNotes = e.target.value;

  setSelectedNote((prev) => {
    // update state locally
    const updatedNote = { ...prev, notes: updatedNotes };

    // update DB immediately with the correct ID
    supabase
      .from("NotesTable")
      .update({ notes: updatedNotes })
      .eq("id", prev.id)
      .then(({ error }) => {
        if (error) console.error("Error updating:", error);
      });

    return updatedNote;
  });
}


  
  async function createNote(){
    try {
      const { data, error } = await supabase
      .from('NotesTable')
      .insert([
        { notes: 'Testing Adding notes'},
      ])
      .select()
      console.log('Success')
    } catch (error) {
      console.log(error)
    }
  }




  return (
    <div className="w-3/4 bg-[#1E1E1E] h-lvh text-white">
      <div className="p-10 flex flex-row justify-between">
        <button className="flex flex-row gap-2 font-semibold text-[#C2C2C5] cursor-pointer" onClick={()=>createNote()}>
          <img src={Create} width={'22px'} height={'13px'} alt="PencilIcon" />
          Create Note
        </button>
        <button className='cursor-pointer'>
          <img src={Trash} alt="Trash" />
        </button>
      </div>

      <div className="flex justify-center">
        <div className="flex flex-col items-start gap-4">
          <p className='text-[#929292] text-xl font-normal'>November 22nd, 2024</p>
          <textarea
            className="text-left text-D4D4D4 p-2 rounded text-[#D4D4D4] focus:outline-none"
            rows={10}
            cols={50}
            value={selectedNote.notes}
            onChange={(e)=>handleChange(e)}
          >
            {selectedNote.notes}
          </textarea>
        </div>
      </div>
    </div>
  );
}

export default RightPane;
