import Logo from '../assets/Logo.png'
import NoteSections from './NoteSections'
import { supabase } from '../../utils/supabase'
import { useEffect,useState } from 'react'
function LeftPane({todays_notes,selNote,handleSelect}) {
  
  return (
    <div className='bg-black w-1/4 p-10 h-lvh'>
        <div className='flex flex-row gap-2'>
            <img src={Logo} alt="PencilLogo"/>
            <h1 className='text-white font-semibold text-[18px]'>Note<span className='text-[#FFAC00]'>Nest</span></h1>
        </div>

        <div>
            <NoteSections period={'Today'} todays_notes={todays_notes} selNote = {selNote} handleSelect={handleSelect}/>
            {/* <NoteSections period={'Yesterday'}/>
            <NoteSections period={'Earlier'}/> */}
        </div>
    </div>
  )
}

export default LeftPane
