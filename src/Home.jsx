import LeftPane from "./HomeSects/LeftPane"
import RightPane from "./HomeSects/RightPane"
import { supabase } from "../utils/supabase"
import { useEffect ,useState} from "react"
function Home() {
  let [today_notes,setTodayNotes] = useState([])
  let [selectedNote,setSelectedNote] = useState({})
  let [editNote,seteditNote] = useState()

  useEffect(()=>{ // Set Loader once with router dom
    async function getAllNotes(){ 
      // { data: NotesTable, error }
      let {data} = await supabase
        .from('NotesTable')
        .select('*')
      setTodayNotes(data.reverse())
      setSelectedNote(data[0])
    }
      getAllNotes()
  },[])

  function handleClickSelectedNote(id){
    //  console.log(id)
      setSelectedNote(today_notes[id])
  }

  return (
    <div className="flex flex-row h-full">
      <LeftPane todays_notes={today_notes} selNote = {selectedNote} handleSelect={handleClickSelectedNote}/>
      <RightPane selectedNote={selectedNote} setSelectedNote={setSelectedNote}/>
    </div>
  )
}

export default Home
