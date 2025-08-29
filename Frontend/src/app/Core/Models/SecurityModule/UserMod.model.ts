export interface UserMod{
    id : number,
    username : string,
    password: string,
    active: boolean,

    personId: number,
    personName: string
}

export interface UserOptionsMod{
    id : number,
    username : string,
    password?: string,
    active: boolean

    personId: number,
}