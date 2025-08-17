function NoteSections({period,todays_notes,selNote,handleSelect}) {

    let arr = todays_notes.map((x,idx)=>{
            return (
                <div className="flex flex-col" key={idx}>
                    <div className={`${selNote.notes == x.notes ? 'bg-[#A1842C]' : ''} w-[248px] py-3 px-5 rounded-lg ml-5 mt-5 hover:bg-[#a67c00]`} onClick={()=>handleSelect(idx)}>
                        <h1 className="text-white truncate">{x.notes}</h1>
                        <div className="flex flex-row gap-3">
                            <span className=" text-[#F4F4F5]">{period}</span>
                            <p className="truncate text-[#D6D6D6]">Tiny house today is being built</p>
                        </div>
                    </div>    
                </div>
            )
        })
  return (
    <div className="mt-10">
        <span className="text-[#F4F4F5]">{period}</span>
        {arr}     
    </div>
  )
}

export default NoteSections
