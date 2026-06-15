export const isOwner=(req,res,next)=>{
    try{
        if(Number(req.params.userID)!=Number(req.user.userID)){
            throw {status:401,message:"Access denied"}
        }
        next();
    }
    catch(err){
        res.status(err.status || 500).json(err.message)
    }
}