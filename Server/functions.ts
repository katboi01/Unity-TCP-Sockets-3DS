/** Create an object from json */
export function castPartial<T>(obj: Partial<T>): T {
    return Object.assign(obj);
}

/** Copy an object */
export function copyAll<T>(obj: T): T {
    let clone = Object.assign({}, obj)
    return clone;
}

/** Remove first instance of object from array */
export function removeFrom<T>(myArray: T[], key: T) {
    const index = myArray.indexOf(key, 0);
    if (index > -1) {
        myArray.splice(index, 1);
    }
}